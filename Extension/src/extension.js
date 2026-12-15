const path = require('node:path');
const vscode = require('vscode');
const csharp = require('./csharp');
const csharpCatalog = require('./catalogs/csharp');

const languages = new Map([
  ['.cs', { id: 'csharp', catalog: csharpCatalog, syntax: csharp }]
]);

function gameplay(document) {
  if (document?.uri.scheme !== 'file') return;

  const folder = vscode.workspace.getWorkspaceFolder(document.uri);
  if (!folder) return;

  const relativePath = path.relative(folder.uri.fsPath, document.uri.fsPath);
  const [root, languageFolder, ...parts] = relativePath.split(path.sep);
  const language = languages.get(path.extname(relativePath).toLowerCase());
  if (root !== 'Game' || !languageFolder || !parts.length || !language) return;

  const world = parts.length > 1 ? parts[0] : '';
  return {
    ...language,
    label: `${languageFolder} / ${world || 'Mundo padrão'}`,
    stateKey: JSON.stringify([folder.uri.toString(), language.id, languageFolder, world])
  };
}

function membersAt(document, offset, profile) {
  const code = profile.syntax.codeOnly(document.getText());
  const access = profile.syntax.memberAccess(code, offset);
  if (!access) return;

  const owner = profile.syntax.receiverType(code, access, profile.catalog);
  const members = Object.hasOwn(profile.catalog.types, owner) && profile.catalog.types[owner];
  if (members) return { owner, members, name: access[2] };
}

function signature(owner, name, member) {
  return `${member.returns} ${owner}.${name}(${member.parameters})`;
}

function documentation(member) {
  return `${member.description}\n\n*Catálogo provisório do Code Market.*`;
}

function activate(context) {
  const selector = Array.from(languages.values(), ({ id }) => ({
    language: id,
    scheme: 'file'
  }));
  const diagnostics = vscode.languages.createDiagnosticCollection('Code Market');
  const treeChanges = new vscode.EventEmitter();

  function unlocked(profile) {
    return new Set(context.workspaceState.get(profile.stateKey, []));
  }

  function updateDiagnostics(document) {
    const profile = gameplay(document);
    if (!profile) return;

    const available = unlocked(profile);
    const known = new Set(profile.catalog.skillGroups.flatMap(group => group.skills));
    const code = profile.syntax.codeOnly(document.getText());
    const warnings = [];
    for (const match of profile.syntax.skillUses(code)) {
      const skill = match[0];
      if (!known.has(skill) || available.has(skill)) continue;

      const range = new vscode.Range(document.positionAt(match.index), document.positionAt(match.index + skill.length));
      const warning = new vscode.Diagnostic(range, `Habilidade ${skill} ainda não marcada para este mundo.`, vscode.DiagnosticSeverity.Warning);
      warning.source = 'Code Market';
      warnings.push(warning);
    }
    diagnostics.set(document.uri, warnings);
  }

  const tree = vscode.window.createTreeView('codeMarket.skills', {
    manageCheckboxStateManually: true,
    treeDataProvider: {
      onDidChangeTreeData: treeChanges.event,
      getChildren(element) {
        if (element?.group) {
          return element.group.skills.map(skill => ({ profile: element.profile, skill }));
        }
        if (element) return [];

        const profile = gameplay(vscode.window.activeTextEditor?.document);
        return profile?.catalog.skillGroups.map(group => ({ profile, group })) ?? [];
      },
      getTreeItem({ profile, group, skill }) {
        if (group) {
          const item = new vscode.TreeItem(group.label, vscode.TreeItemCollapsibleState.Expanded);
          item.id = `${profile.stateKey}/${group.label}`;
          return item;
        }

        const item = new vscode.TreeItem(skill);
        item.id = `${profile.stateKey}/${skill}`;
        item.checkboxState = unlocked(profile).has(skill)
          ? vscode.TreeItemCheckboxState.Checked
          : vscode.TreeItemCheckboxState.Unchecked;
        return item;
      }
    }
  });

  function refreshTree() {
    const profile = gameplay(vscode.window.activeTextEditor?.document);
    tree.description = profile?.label;
    tree.message = profile ? undefined : 'Abra um script C# dentro de Game/ para selecionar o mundo.';
    treeChanges.fire();
  }

  context.subscriptions.push(
    diagnostics,
    treeChanges,
    tree,
    vscode.window.onDidChangeActiveTextEditor(refreshTree),
    vscode.workspace.onDidOpenTextDocument(updateDiagnostics),
    vscode.workspace.onDidChangeTextDocument(event => updateDiagnostics(event.document)),
    vscode.workspace.onDidCloseTextDocument(document => diagnostics.delete(document.uri)),
    tree.onDidChangeCheckboxState(async ({ items }) => {
      const changes = new Map();
      for (const [{ profile, skill }, state] of items) {
        if (!skill) continue;
        const key = profile.stateKey;
        if (!changes.has(key)) changes.set(key, unlocked(profile));
        const skills = changes.get(key);
        if (state === vscode.TreeItemCheckboxState.Checked) skills.add(skill);
        else skills.delete(skill);
      }

      try {
        await Promise.all(Array.from(changes, ([key, skills]) => context.workspaceState.update(key, [...skills])));
      } catch {
        void vscode.window.showErrorMessage('Code Market: não foi possível salvar as habilidades.');
      }
      refreshTree();
      vscode.workspace.textDocuments.forEach(updateDiagnostics);
    }),
    vscode.languages.registerHoverProvider(selector, {
      provideHover(document, position) {
        const profile = gameplay(document);
        const range = document.getWordRangeAtPosition(position, /[A-Za-z_]\w*/);
        if (!profile || !range) return;

        const result = membersAt(document, document.offsetAt(range.end), profile);
        const name = document.getText(range);
        if (result?.name !== name || !Object.hasOwn(result.members, name)) return;

        const member = result.members[name];
        const content = new vscode.MarkdownString();
        content.appendCodeblock(signature(result.owner, name, member), profile.id);
        content.appendMarkdown(documentation(member));
        return new vscode.Hover(content, range);
      }
    }),
    vscode.languages.registerCompletionItemProvider(selector, {
      provideCompletionItems(document, position) {
        const profile = gameplay(document);
        if (!profile) return;

        const result = membersAt(document, document.offsetAt(position), profile);
        if (!result) return;

        const start = position.translate(0, -(result.name?.length ?? 0));
        const word = document.getWordRangeAtPosition(position, /[A-Za-z_]\w*/);
        const end = word?.start.isEqual(start) ? word.end : position;
        const range = { inserting: new vscode.Range(start, position), replacing: new vscode.Range(start, end) };
        return Object.entries(result.members).map(([name, member]) => {
          const item = new vscode.CompletionItem(name, vscode.CompletionItemKind.Method);
          item.range = range;
          item.detail = signature(result.owner, name, member);
          item.documentation = new vscode.MarkdownString(documentation(member));
          return item;
        });
      }
    }, '.')
  );

  refreshTree();
  vscode.workspace.textDocuments.forEach(updateDiagnostics);
}

module.exports = { activate };

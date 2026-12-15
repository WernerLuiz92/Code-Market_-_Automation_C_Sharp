// Preserva offsets ao omitir comentários, diretivas e literais da análise.
function codeOnly(source) {
  const nonCode = /\/\/[^\r\n]*|\/\*[\s\S]*?(?:\*\/|$)|^[ \t]*#[^\r\n]*|\$*("{3,})[\s\S]*?(?:\1|$)|(?:\$?@|@\$)"(?:""|[^"])*(?:"|$)|\$?"(?:\\[^\r\n]|[^"\\\r\n])*"?|'(?:\\[^\r\n]|[^'\\\r\n])*'?/gm;
  return source.replace(nonCode, match => match.replace(/[^\r\n]/g, ' '));
}

function memberAccess(code, offset) {
  const access = /(?<![\w@.])([A-Za-z_]\w*)\s*\??\.\s*([A-Za-z_]\w*)?$/;
  return access.exec(code.slice(0, offset));
}

function receiverType(code, access, catalog) {
  const receiver = access[1];
  const scopes = [new Map(Object.entries(catalog.globals))];
  const declarations = /[{}]|\b([A-Za-z_]\w*)\s+([A-Za-z_]\w*)\s*(?==|;)(?:=\s*([A-Za-z_]\w*)\s*\.\s*([A-Za-z_]\w*)\s*\()?/g;

  for (const match of code.slice(0, access.index).matchAll(declarations)) {
    if (match[0] === '{') {
      scopes.push(new Map());
    } else if (match[0] === '}') {
      if (scopes.length > 1) scopes.pop();
    } else {
      const [, declaredType, name, target, method] = match;
      const owner = scopes.findLast(scope => scope.has(target))?.get(target);
      const inferredType = catalog.types[owner]?.[method]?.returns;
      scopes.at(-1).set(name, declaredType === 'var' ? inferredType : declaredType);
    }
  }

  return scopes.findLast(scope => scope.has(receiver))?.get(receiver);
}

function skillUses(code) {
  const syntax = /(?<![\w@])(?:if|for)(?=\s*\()|(?<![\w@])else\b/g;
  return code.matchAll(syntax);
}

module.exports = { codeOnly, memberAccess, receiverType, skillUses };

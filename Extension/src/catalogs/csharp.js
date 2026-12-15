// Catálogo provisório baseado nas chamadas de Game/C#/main.cs.
module.exports = {
  label: 'C#',
  globals: { robot: 'Robot', store: 'Store' },
  types: {
    Robot: {
      TakeOrder: {
        returns: 'Order',
        parameters: '',
        description: 'Pega o pedido do cliente no caixa. Pode retornar `null` quando não há pedido disponível.'
      },
      GetCustomer: {
        returns: 'Customer',
        parameters: '',
        description: 'Obtém o cliente no caixa. Pode retornar `null`.'
      },
      GetX: {
        returns: 'int',
        parameters: '',
        description: 'Obtém a coordenada horizontal do robô.'
      },
      GetY: {
        returns: 'int',
        parameters: '',
        description: 'Obtém a coordenada vertical do robô.'
      }
    },
    Store: {
      GetHour: {
        returns: 'int',
        parameters: '',
        description: 'Obtém a hora atual no jogo.'
      },
      CallDelivery: {
        returns: 'bool',
        parameters: 'List<Product> list',
        description: 'Solicita uma entrega dos produtos da lista.'
      }
    },
    Order: {
      GetCount: {
        returns: 'int',
        parameters: 'Product product',
        description: 'Obtém a quantidade pedida do produto.'
      },
      GetRemaining: {
        returns: 'int',
        parameters: 'Product product',
        description: 'Obtém a quantidade do produto que ainda falta colocar na sacola.'
      }
    },
    Customer: {
      IsAdult: {
        returns: 'bool',
        parameters: '',
        description: 'Indica se o cliente é adulto.'
      }
    }
  },
  skillGroups: [
    { label: 'Condicionais', skills: ['if', 'else'] },
    { label: 'Laços', skills: ['for'] }
  ]
};

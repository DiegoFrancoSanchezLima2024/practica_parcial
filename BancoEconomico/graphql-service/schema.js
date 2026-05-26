const { 
  GraphQLObjectType, 
  GraphQLString, 
  GraphQLSchema, 
  GraphQLList, 
  GraphQLNonNull, 
  GraphQLFloat,
  GraphQLInt
} = require('graphql');
const { Cuenta, Movimiento } = require('./database');

// Definición del tipo Movimiento en GraphQL
const MovimientoType = new GraphQLObjectType({
  name: 'Movimiento',
  fields: {
    id: { type: GraphQLInt },
    cuenta: { type: GraphQLString },
    fecha: { type: GraphQLString },
    monto: { type: GraphQLFloat }
  }
});

// Definición del tipo Cuenta en GraphQL
const CuentaType = new GraphQLObjectType({
  name: 'Cuenta',
  fields: {
    cuenta: { type: GraphQLString },
    ci: { type: GraphQLString },
    nombres: { type: GraphQLString },
    apellidos: { type: GraphQLString },
    saldo: { type: GraphQLFloat },
    movimientos: {
      type: new GraphQLList(MovimientoType),
      resolve(parent, args) {
        return Movimiento.findAll({ where: { cuenta: parent.cuenta } });
      }
    }
  }
});

// Definición de las consultas (queries)
const RootQuery = new GraphQLObjectType({
  name: 'RootQueryType',
  fields: {
    cuentas: {
      type: new GraphQLList(CuentaType),
      resolve(parent, args) {
        return Cuenta.findAll();
      }
    },
    cuenta: {
      type: CuentaType,
      args: { cuenta: { type: new GraphQLNonNull(GraphQLString) } },
      resolve(parent, args) {
        return Cuenta.findByPk(args.cuenta);
      }
    }
  }
});

// Definición de las mutaciones
const Mutation = new GraphQLObjectType({
  name: 'Mutation',
  fields: {
    actualizarSaldo: {
      type: CuentaType,
      args: {
        cuenta: { type: new GraphQLNonNull(GraphQLString) },
        monto: { type: new GraphQLNonNull(GraphQLFloat) } // Puede ser positivo (crédito) o negativo (débito)
      },
      resolve(parent, args) {
        return Cuenta.findByPk(args.cuenta)
          .then(cuenta => {
            if (!cuenta) {
              throw new Error('La cuenta del Banco Económico no existe.');
            }
            
            const nuevoSaldo = parseFloat(cuenta.saldo) + parseFloat(args.monto);
            if (nuevoSaldo < 0) {
              throw new Error('Fondos insuficientes en la cuenta de origen del Banco Económico.');
            }
            
            // Actualizar el saldo
            return cuenta.update({ saldo: nuevoSaldo })
              .then(updatedCuenta => {
                // Crear el registro de movimiento
                return Movimiento.create({
                  cuenta: args.cuenta,
                  monto: args.monto,
                  fecha: new Date()
                }).then(() => {
                  return updatedCuenta;
                });
              });
          });
      }
    }
  }
});

// Exporta el esquema GraphQL
module.exports = new GraphQLSchema({
  query: RootQuery,
  mutation: Mutation
});

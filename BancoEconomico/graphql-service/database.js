const { Sequelize } = require('sequelize');

// Configuración de la conexión a la base de datos mysql de XAMPP para el Banco Económico
const sequelize = new Sequelize('banco_economico_db', 'root', '', {
  host: 'localhost',
  dialect: 'mysql',
  logging: false
});

// Modelo de Cuenta
const Cuenta = sequelize.define('Cuenta', {
  cuenta: {
    type: Sequelize.STRING(20),
    allowNull: false,
    primaryKey: true
  },
  ci: {
    type: Sequelize.STRING(20),
    allowNull: false
  },
  nombres: {
    type: Sequelize.STRING(50),
    allowNull: false
  },
  apellidos: {
    type: Sequelize.STRING(50),
    allowNull: false
  },
  saldo: {
    type: Sequelize.DECIMAL(15, 2),
    allowNull: false,
    defaultValue: 0.00
  }
}, {
  tableName: 'cuentas',
  timestamps: false // No requerimos created_at/updated_at en cuentas para coincidir con la base de datos
});

// Modelo de Movimiento
const Movimiento = sequelize.define('Movimiento', {
  id: {
    type: Sequelize.INTEGER,
    primaryKey: true,
    autoIncrement: true
  },
  cuenta: {
    type: Sequelize.STRING(20),
    allowNull: false,
    references: {
      model: Cuenta,
      key: 'cuenta'
    }
  },
  fecha: {
    type: Sequelize.DATE,
    allowNull: false,
    defaultValue: Sequelize.NOW
  },
  monto: {
    type: Sequelize.DECIMAL(15, 2),
    allowNull: false
  }
}, {
  tableName: 'movimientos',
  timestamps: false
});

// Definir relaciones
Cuenta.hasMany(Movimiento, { foreignKey: 'cuenta', as: 'movimientos' });
Movimiento.belongsTo(Cuenta, { foreignKey: 'cuenta' });

module.exports = { sequelize, Cuenta, Movimiento };

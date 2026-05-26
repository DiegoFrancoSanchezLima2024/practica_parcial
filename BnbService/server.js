const express = require('express');
const mysql = require('mysql2');
const cors = require('cors');

const app = express();
const PORT = 8001;

app.use(cors());
app.use(express.json());

// Configuración de la conexión a la base de datos bnb_db en XAMPP
const db = mysql.createConnection({
  host: 'localhost',
  user: 'root',
  password: '',
  database: 'bnb_db'
});

db.connect((err) => {
  if (err) {
    console.error('Error al conectar a la base de datos bnb_db en XAMPP:', err);
    console.error('Por favor, asegúrate de levantar Apache y MySQL en tu panel XAMPP.');
  } else {
    console.log('Conectado exitosamente a la base de datos MySQL (bnb_db) en XAMPP.');
  }
});

// Endpoint principal: Obtener cuenta por número
app.get('/api/cuenta/:cuenta', (req, res) => {
  const cuentaId = req.params.cuenta;
  const sql = 'SELECT * FROM cuentas WHERE cuenta = ?';
  
  db.query(sql, [cuentaId], (err, results) => {
    if (err) {
      console.error(err);
      return res.status(500).json({ error: 'Error interno del servidor.' });
    }
    
    if (results.length === 0) {
      return res.status(404).json({ error: 'La cuenta no existe.' });
    }
    
    res.json(results[0]);
  });
});

// Endpoint principal: Modificar saldo de cuenta (RESTful API PUT)
app.put('/api/cuenta/:cuenta', (req, res) => {
  const cuentaId = req.params.cuenta;
  const { saldo } = req.body;
  
  if (saldo === undefined || isNaN(saldo)) {
    return res.status(400).json({ error: 'Se requiere un campo "saldo" numérico válido en el cuerpo.' });
  }

  // Primero verificar si la cuenta existe
  const checkSql = 'SELECT * FROM cuentas WHERE cuenta = ?';
  db.query(checkSql, [cuentaId], (err, results) => {
    if (err) {
      console.error(err);
      return res.status(500).json({ error: 'Error interno del servidor.' });
    }
    
    if (results.length === 0) {
      return res.status(404).json({ error: 'La cuenta no existe.' });
    }
    
    // Actualizar el saldo
    const updateSql = 'UPDATE cuentas SET saldo = ? WHERE cuenta = ?';
    db.query(updateSql, [saldo, cuentaId], (updateErr) => {
      if (updateErr) {
        console.error(updateErr);
        return res.status(500).json({ error: 'Error al actualizar el saldo.' });
      }
      
      res.json({
        mensaje: 'Saldo actualizado correctamente.',
        cuenta: cuentaId,
        saldo: parseFloat(saldo)
      });
    });
  });
});

// Ruta base
app.get('/', (req, res) => {
  res.send('Servicio REST del Banco Nacional de Bolivia (BNB) activo. Port: 8001');
});

app.listen(PORT, () => {
  console.log(`Servicio REST de BNB corriendo en http://localhost:${PORT}`);
});

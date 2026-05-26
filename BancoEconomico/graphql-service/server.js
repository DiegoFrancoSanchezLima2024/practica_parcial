const express = require('express');
const { graphqlHTTP } = require('express-graphql');
const cors = require('cors');
const schema = require('./schema');
const { sequelize } = require('./database');

const app = express();
const PORT = 8002;

app.use(cors());

// Configurar el endpoint de GraphQL
app.use('/graphql', graphqlHTTP({
  schema: schema,
  graphiql: true // Activar GraphiQL para pruebas interactivas
}));

// Conectar a la base de datos MySQL e iniciar el servidor
sequelize.authenticate()
  .then(() => {
    console.log('Conexión con banco_economico_db en MySQL establecida con éxito.');
    app.listen(PORT, () => {
      console.log(`Servicio GraphQL del Banco Económico corriendo en http://localhost:${PORT}/graphql`);
    });
  })
  .catch(err => {
    console.error('Error al conectar a la base de datos mysql banco_economico_db:', err);
    console.error('Por favor, verifica que XAMPP esté corriendo y la base de datos importada.');
  });

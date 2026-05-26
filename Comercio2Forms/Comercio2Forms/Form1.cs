using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Comercio2Forms
{
    public partial class Form1 : Form
    {
        private string jwtToken = null;
        private readonly HttpClient httpClient = new HttpClient();
        
        private const string REST_API_BASE = "http://localhost:8000/api";
        private const string SOAP_SERVICE_URL = "http://localhost:8003/BancoEconomicoSoap.asmx";

        public Form1()
        {
            InitializeComponent();
        }

        // ==========================================
        // 1. AUTENTICACIÓN REST (OBTENER JWT)
        // ==========================================
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Por favor, ingresa el correo y la contraseña.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Conectando...";

            try
            {
                var payload = new { email = email, password = password };
                string jsonPayload = JsonConvert.SerializeObject(payload);
                HttpContent content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.PostAsync($"{REST_API_BASE}/login", content);
                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    JObject resultObj = JObject.Parse(jsonResponse);
                    jwtToken = resultObj["token"]?.ToString();
                    txtToken.Text = jwtToken;
                    MessageBox.Show("Autenticación exitosa. Token JWT cargado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    JObject errorObj = JObject.Parse(jsonResponse);
                    string errorMsg = errorObj["error"]?.ToString() ?? "Error de credenciales.";
                    MessageBox.Show($"Fallo al autenticar: {errorMsg}", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión: {ex.Message}\n¿Aseguraste levantar el servidor Laravel en el puerto 8000?", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Autenticar JWT";
            }
        }

        // ==========================================
        // 2. PASARELA DE TRANSACCIONES (REST CON JWT)
        // ==========================================
        private async void btnTransferir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(jwtToken))
            {
                MessageBox.Show("Debes autenticarte primero (Paso 1) para obtener un token JWT válido.", "No Autorizado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cuentaOrigen = txtCuentaOrigen.Text.Trim();
            string cuentaDestino = txtCuentaDestino.Text.Trim();
            string montoText = txtMonto.Text.Trim();

            if (string.IsNullOrEmpty(cuentaOrigen) || string.IsNullOrEmpty(cuentaDestino) || string.IsNullOrEmpty(montoText))
            {
                MessageBox.Show("Por favor, rellena todos los campos de la transacción.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(montoText, out double monto) || monto <= 0)
            {
                MessageBox.Show("El monto ingresado debe ser un número positivo.", "Monto inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnTransferir.Enabled = false;
            btnTransferir.Text = "Procesando...";

            try
            {
                string fechaActual = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var transactionPayload = new
                {
                    fecha = fechaActual,
                    cuentaOrigen = cuentaOrigen,
                    cuentaDestino = cuentaDestino,
                    monto = monto
                };

                string jsonPayload = JsonConvert.SerializeObject(transactionPayload);
                HttpContent content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                // Configurar encabezado de autorización JWT
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {jwtToken}");

                HttpResponseMessage response = await httpClient.PostAsync($"{REST_API_BASE}/transaccion", content);
                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    JObject resultObj = JObject.Parse(jsonResponse);
                    string transaccionId = resultObj["transaccion_id"]?.ToString();
                    string mensaje = resultObj["detalles"]?.ToString() ?? "Transacción exitosa.";
                    MessageBox.Show($"¡Transacción Exitosa!\nID Transacción: #{transaccionId}\n\nDetalles: {mensaje}", "Operación Completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string errorMsg = "La transacción ha sido rechazada por el Intermediador.";
                    try
                    {
                        JObject errorObj = JObject.Parse(jsonResponse);
                        errorMsg = errorObj["error"]?.ToString() ?? errorMsg;
                    }
                    catch { }
                    MessageBox.Show($"Fallo en la transacción:\n{errorMsg}", "Error de Transacción", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al enviar la transacción: {ex.Message}", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnTransferir.Enabled = true;
                btnTransferir.Text = "Confirmar Pago REST";
            }
        }

        // ==========================================
        // 3. CONSULTA SOAP (BANCO ECONÓMICO)
        // ==========================================
        private void btnConsultarSoap_Click(object sender, EventArgs e)
        {
            string cuentaSoap = txtCuentaSoap.Text.Trim();

            if (string.IsNullOrEmpty(cuentaSoap))
            {
                MessageBox.Show("Ingresa el número de cuenta a consultar.", "Cuenta vacía", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnConsultarSoap.Enabled = false;
            btnConsultarSoap.Text = "Consultando...";

            try
            {
                // 1. Consultar Saldo vía SOAP
                double saldo = CallSoapConsultarSaldo(cuentaSoap);
                lblSaldoSoap.Text = $"Bs {saldo:N2}";

                // 2. Consultar Historial de Movimientos vía SOAP
                List<MovementItem> movimientos = CallSoapHistorial(cuentaSoap);
                
                // Cargar en el DataGridView
                DataTable dt = new DataTable();
                dt.Columns.Add("Fecha y Hora", typeof(string));
                dt.Columns.Add("Monto (Bs)", typeof(string));

                foreach (var mov in movimientos)
                {
                    string sign = mov.Monto >= 0 ? "+" : "";
                    string colorAmount = $"{sign}Bs {mov.Monto:N2}";
                    dt.Rows.Add(mov.Fecha, colorAmount);
                }

                dgvMovimientos.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error SOAP:\n{ex.Message}\n¿Aseguraste correr el servicio SOAP de C# en el puerto 8003?", "Error de Servicio SOAP", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnConsultarSoap.Enabled = true;
                btnConsultarSoap.Text = "Consultar SOAP";
            }
        }

        // LLAMADA NATIVA HTTP POST SOAP: consultarSaldo
        private double CallSoapConsultarSaldo(string cuenta)
        {
            string soapEnvelope = 
                "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" +
                "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">\n" +
                "  <soap:Body>\n" +
                "    <consultarSaldo xmlns=\"http://bancoeconomico.com.bo/\">\n" +
                "      <cuenta>" + cuenta + "</cuenta>\n" +
                "    </consultarSaldo>\n" +
                "  </soap:Body>\n" +
                "</soap:Envelope>";

            string responseXml = ExecuteSoapRequest("consultarSaldo", soapEnvelope);

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(responseXml);

            // Namespace Manager
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(doc.NameTable);
            nsmgr.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");
            nsmgr.AddNamespace("ns", "http://bancoeconomico.com.bo/");

            XmlNode resultNode = doc.SelectSingleNode("//ns:consultarSaldoResult", nsmgr);
            if (resultNode != null)
            {
                return double.Parse(resultNode.InnerText);
            }

            throw new Exception("No se pudo obtener la respuesta del saldo desde el servicio SOAP.");
        }

        // LLAMADA NATIVA HTTP POST SOAP: historial
        private List<MovementItem> CallSoapHistorial(string cuenta)
        {
            string soapEnvelope = 
                "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" +
                "<soap:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">\n" +
                "  <soap:Body>\n" +
                "    <historial xmlns=\"http://bancoeconomico.com.bo/\">\n" +
                "      <cuenta>" + cuenta + "</cuenta>\n" +
                "    </historial>\n" +
                "  </soap:Body>\n" +
                "</soap:Envelope>";

            string responseXml = ExecuteSoapRequest("historial", soapEnvelope);

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(responseXml);

            XmlNamespaceManager nsmgr = new XmlNamespaceManager(doc.NameTable);
            nsmgr.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");
            nsmgr.AddNamespace("ns", "http://bancoeconomico.com.bo/");

            XmlNodeList movementNodes = doc.SelectNodes("//ns:Movimiento", nsmgr);
            List<MovementItem> list = new List<MovementItem>();

            if (movementNodes != null)
            {
                foreach (XmlNode node in movementNodes)
                {
                    string fecha = node.SelectSingleNode("ns:fecha", nsmgr)?.InnerText ?? "N/A";
                    string montoStr = node.SelectSingleNode("ns:monto", nsmgr)?.InnerText ?? "0";
                    double monto = double.Parse(montoStr);

                    list.Add(new MovementItem { Fecha = fecha, Monto = monto });
                }
            }

            return list;
        }

        // MÉTODO AUXILIAR DE RED PARA ENVIAR SOAP EN C#
        private string ExecuteSoapRequest(string actionName, string xmlEnvelope)
        {
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(SOAP_SERVICE_URL);
            webRequest.Headers.Add("SOAPAction", $"\"http://bancoeconomico.com.bo/{actionName}\"");
            webRequest.ContentType = "text/xml;charset=\"utf-8\"";
            webRequest.Accept = "text/xml";
            webRequest.Method = "POST";

            using (Stream stream = webRequest.GetRequestStream())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(xmlEnvelope);
                stream.Write(bytes, 0, bytes.Length);
            }

            using (WebResponse response = webRequest.GetResponse())
            {
                using (StreamReader rd = new StreamReader(response.GetResponseStream()))
                {
                    return rd.ReadToEnd();
                }
            }
        }
    }

    // Clase modelo local para mapear la grilla
    public class MovementItem
    {
        public string Fecha { get; set; }
        public double Monto { get; set; }
    }
}

// Lógica del Cliente Web - Comercio 1

const API_BASE = 'http://localhost:8000/api';

// Elementos DOM
const sectionLogin = document.getElementById('sectionLogin');
const sectionTransaction = document.getElementById('sectionTransaction');
const sectionResult = document.getElementById('sectionResult');
const formLogin = document.getElementById('formLogin');
const formTransaction = document.getElementById('formTransaction');
const loginEmail = document.getElementById('loginEmail');
const loginPassword = document.getElementById('loginPassword');
const tokenDisplay = document.getElementById('tokenDisplay');
const btnLogout = document.getElementById('btnLogout');
const headerUserArea = document.getElementById('headerUserArea');
const loggedInUser = document.getElementById('loggedInUser');
const fechaInput = document.getElementById('fecha');
const btnCopyToken = document.getElementById('btnCopyToken');

const loginSpinner = document.getElementById('loginSpinner');
const transferSpinner = document.getElementById('transferSpinner');
const btnLoginSubmit = document.getElementById('btnLoginSubmit');
const btnTransferSubmit = document.getElementById('btnTransferSubmit');

const resultIcon = document.getElementById('resultIcon');
const resultTitle = document.getElementById('resultTitle');
const resultMessage = document.getElementById('resultMessage');
const resultDetails = document.getElementById('resultDetails');
const btnResultClose = document.getElementById('btnResultClose');

// Cargar estado inicial
document.addEventListener('DOMContentLoaded', () => {
  // Establecer fecha actual formateada
  const now = new Date();
  fechaInput.value = now.toISOString().slice(0, 19).replace('T', ' ');

  // Comprobar si existe un token JWT activo en localStorage
  const token = localStorage.getItem('jwt_token');
  const userEmail = localStorage.getItem('user_email');
  
  if (token && userEmail) {
    showDashboard(token, userEmail);
  }
});

// LOGIN FLOW
formLogin.addEventListener('submit', async (e) => {
  e.preventDefault();
  
  // Mostrar Spinner
  loginSpinner.style.display = 'inline-block';
  btnLoginSubmit.disabled = true;
  
  const email = loginEmail.value.trim();
  const password = loginPassword.value.trim();

  try {
    const response = await fetch(`${API_BASE}/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email, password })
    });

    const data = await response.json();

    if (!response.ok) {
      throw new Error(data.error || 'Credenciales inválidas. Verifica tu base de datos.');
    }

    // Guardar token JWT y correo
    localStorage.setItem('jwt_token', data.token);
    localStorage.setItem('user_email', email);
    
    showToast('Sesión iniciada correctamente', 'success');
    showDashboard(data.token, email);

  } catch (error) {
    console.error(error);
    showToast(error.message, 'error');
  } finally {
    loginSpinner.style.display = 'none';
    btnLoginSubmit.disabled = false;
  }
});

// LOGOUT FLOW
btnLogout.addEventListener('click', () => {
  localStorage.removeItem('jwt_token');
  localStorage.removeItem('user_email');
  
  sectionTransaction.style.display = 'none';
  headerUserArea.style.display = 'none';
  sectionLogin.style.display = 'block';
  
  showToast('Sesión cerrada correctamente', 'success');
});

// COPY TOKEN TO CLIPBOARD
btnCopyToken.addEventListener('click', () => {
  const token = localStorage.getItem('jwt_token');
  if (token) {
    navigator.clipboard.writeText(token);
    showToast('Token JWT copiado al portapapeles', 'success');
  }
});

// TRANSACTION FLOW
formTransaction.addEventListener('submit', async (e) => {
  e.preventDefault();

  const token = localStorage.getItem('jwt_token');
  if (!token) {
    showToast('Token JWT no válido o expirado. Inicia sesión.', 'error');
    return;
  }

  // Mostrar Spinner
  transferSpinner.style.display = 'inline-block';
  btnTransferSubmit.disabled = true;

  const cuentaOrigen = document.getElementById('cuentaOrigen').value.trim();
  const cuentaDestino = document.getElementById('cuentaDestino').value.trim();
  const monto = parseFloat(document.getElementById('monto').value);
  const fecha = fechaInput.value;

  try {
    const response = await fetch(`${API_BASE}/transaccion`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify({
        fecha,
        cuentaOrigen,
        cuentaDestino,
        monto
      })
    });

    const data = await response.ok ? await response.json() : null;

    if (!response.ok) {
      const errorData = await response.json().catch(() => ({}));
      throw new Error(errorData.error || 'La transacción ha sido rechazada por el Intermediador.');
    }

    // Mostrar modal de Éxito
    showResultModal(true, data);

  } catch (error) {
    console.error(error);
    // Mostrar modal de Error
    showResultModal(false, { error: error.message, cuentaOrigen, cuentaDestino, monto });
  } finally {
    transferSpinner.style.display = 'none';
    btnTransferSubmit.disabled = false;
  }
});

// Cerrar modal de resultados
btnResultClose.addEventListener('click', () => {
  sectionResult.style.display = 'none';
  // Actualizar fecha para la siguiente transacción
  const now = new Date();
  fechaInput.value = now.toISOString().slice(0, 19).replace('T', ' ');
});

// AUXILIAR FUNCTIONS

function showDashboard(token, email) {
  sectionLogin.style.display = 'none';
  sectionTransaction.style.display = 'block';
  headerUserArea.style.display = 'flex';
  
  loggedInUser.textContent = email;
  tokenDisplay.textContent = token;
}

function showToast(message, type = 'success') {
  const container = document.getElementById('toastContainer');
  const toast = document.createElement('div');
  toast.className = `toast toast-${type}`;
  
  const icon = type === 'success' ? '✓' : '✕';
  toast.innerHTML = `<span>${icon}</span><p>${message}</p>`;
  
  container.appendChild(toast);
  
  // Remover después de 4 segundos
  setTimeout(() => {
    toast.classList.add('fade-out');
    toast.addEventListener('animationend', () => {
      toast.remove();
    });
  }, 4000);
}

function showResultModal(isSuccess, data) {
  sectionResult.style.display = 'flex';
  
  if (isSuccess) {
    resultIcon.className = 'result-icon';
    resultIcon.innerHTML = '✓';
    resultTitle.textContent = 'Transacción Exitosa';
    resultMessage.textContent = 'El pago se procesó y las cuentas bancarias fueron actualizadas correctamente en tiempo real.';
    
    resultDetails.innerHTML = `
      <div class="result-row">
        <span>ID Transacción:</span>
        <span>#${data.transaccion_id || 'N/A'}</span>
      </div>
      <div class="result-row">
        <span>Cuenta Origen:</span>
        <span>${data.cuenta_origen || 'N/A'}</span>
      </div>
      <div class="result-row">
        <span>Cuenta Destino:</span>
        <span>${data.cuenta_destino || 'N/A'}</span>
      </div>
      <div class="result-row">
        <span>Monto Transferido:</span>
        <span style="color: #10b981; font-weight: bold;">Bs ${parseFloat(data.monto).toFixed(2)}</span>
      </div>
      <div class="result-row">
        <span>Estado:</span>
        <span style="color: #10b981; font-weight: bold;">${data.resultado || 'EXITOSO'}</span>
      </div>
      <div class="result-row">
        <span>Detalles:</span>
        <span>${data.detalles || 'Operación efectuada con éxito'}</span>
      </div>
    `;
  } else {
    resultIcon.className = 'result-icon error-state';
    resultIcon.innerHTML = '✕';
    resultTitle.textContent = 'Transacción Fallida';
    resultMessage.textContent = 'La transacción no pudo ser completada por el Intermediador de Pagos.';
    
    resultDetails.innerHTML = `
      <div class="result-row">
        <span>Cuenta Origen:</span>
        <span>${data.cuentaOrigen || 'N/A'}</span>
      </div>
      <div class="result-row">
        <span>Cuenta Destino:</span>
        <span>${data.cuentaDestino || 'N/A'}</span>
      </div>
      <div class="result-row">
        <span>Monto Requerido:</span>
        <span style="color: #ef4444; font-weight: bold;">Bs ${parseFloat(data.monto || 0).toFixed(2)}</span>
      </div>
      <div class="result-row">
        <span>Motivo de Falla:</span>
        <span style="color: #ef4444; font-weight: bold;">${data.error || 'Fondos Insuficientes / Cuenta Inválida'}</span>
      </div>
    `;
  }
}

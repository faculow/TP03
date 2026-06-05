const inputLetra = document.getElementById("letraId");
const inputPalabra = document.getElementById("palabraId");
const divGuiones = document.getElementById("guiones");
const divIntentos = document.getElementById("intentos");
const divGanador = document.getElementById("ganador");
let intentos = 0;
let letrasAdivinadas = [];
let juegoTerminado = false;
function enviar() {

    if (juegoTerminado) return;

    const palabra = inputPalabra.value.toUpperCase();
    const letra = inputLetra.value.toUpperCase();

    if (letra.length === 0) return;

    let esLetra = false;
    const codigo = letra.charCodeAt(0);
    if (codigo >= 65 && codigo <= 90) {
        esLetra = true;
    }

    if (!esLetra) {
        inputLetra.value = "";
        return;
    }

    let letraRepetida = false;
    for (let i = 0; i < letrasAdivinadas.length; i++) {
        if (letrasAdivinadas[i] === letra) {
            letraRepetida = true;
        }
    }

    if (!letraRepetida) {
        let letraEncontrada = false;
        for (let i = 0; i < palabra.length; i++) {
            if (palabra[i] === letra) {
                letraEncontrada = true;
            }
        }

        if (letraEncontrada) {
            letrasAdivinadas[letrasAdivinadas.length] = letra;
        } else {
            intentos = intentos + 1;
        }
    }

    actualizarVista(palabra);
    inputLetra.value = "";
}   
function actualizarVista(palabra) {
    let guiones = "";
    let letrasRestantes = 0;

    for (let i = 0; i < palabra.length; i++) {
        let encontrada = false;
        for (let j = 0; j < letrasAdivinadas.length; j++) {
            if (letrasAdivinadas[j] === palabra[i]) {
                encontrada = true;
            }
        }
        if (encontrada) {
            guiones = guiones + "<p>" + palabra[i] + "</p>";
        } else {
            guiones = guiones + "<p>_</p>";
            letrasRestantes = letrasRestantes + 1;
        }
    }

    divGuiones.innerHTML = guiones;
    divIntentos.innerHTML = "Intentos = " + intentos;

    if (letrasRestantes === 0) {
        divGanador.innerHTML = "Ganador = ¡Ganaste!";
        juegoTerminado = true;
        document.getElementById("btnReiniciar").disabled = false;
    } else if (intentos >= 10) {
        divGanador.innerHTML = "Ganador = Perdiste. La palabra era: " + palabra;
        juegoTerminado = true;
        document.getElementById("btnReiniciar").disabled = false;
    } else {
        divGanador.innerHTML = "Ganador = ";
    }
}

function reiniciar(){
    location.reload();
}
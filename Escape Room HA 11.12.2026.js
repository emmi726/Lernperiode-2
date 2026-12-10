let inventar = [];


function spielStarten() {
    alert("Du wachst in einem dunklen Zimmer auf...");

    document.getElementById("startbildschirm").style.display = "none";
    document.getElementById("schlafzimmer").style.display = "block";
}
function schrankUntersuchen() {
    if (inventar.includes("Schlüsssel")){
    alert("Du öffnest den Schrank. Darin liegt ein Schlüssel!");
    }
    else {
        let antwort = confirm("Du findest einen Schlüssel! Möchtest du ihn einsammeln?");

        if(anwort == true) {
            inventar.push("Schlüssel");
            alert("Du hast den Schlüssel eingesammelt!");
            inventarAnzeigen();
        }
    }
}

function tischUntersuchen() {
    if(inventar.includes("Brief")){
    alert("Du hast den Brief bereits eingesammelt.");
    }
    else {
        let antwort = confirm("Du findest einen Brief. Möchtest du ihn einsammeln?");
        if(antwort == true){
            inventar.push("Brief");
            alert("Du hast den Brief eingesammelt!");
            inventarAnzeigen();
        }
    }
}
function tuerUntersuchen() {
    alert("Die Tür ist verschlossen. Du brauchst einen Schlüssel!");
}
function inventarAnzeigen(){
    if(inventar.length ==0){
        document.getElementById("inventarText").innerText ="Dein Inventar ist noch leer.";
    }
    else {
        document.getElemtById("inventarText").innerText = inventar.join(", ");
    }
}

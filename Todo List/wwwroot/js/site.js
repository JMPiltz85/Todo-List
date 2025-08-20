// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function checkPriorityInUse() {
    const maxIndex = document.getElementById("maxIndex").value;
    const enteredPriority = document.getElementById("priority").value;

    let notInUse = true;

    for (let i = 1; i < maxIndex; i++) {
        let priorityID = "prior" + i;
        let existingPriority = document.getElementById(priorityID).innerText;

        if (enteredPriority === existingPriority) {
            notInUse = false;
            break;
        }
    }

    if (!notInUse) {
        alert("The entered priority ${enteredPriority} is already in use. Please select another one.");
    }

    return notInUse;
}
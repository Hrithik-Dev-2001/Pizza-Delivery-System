// Shows the chosen picture before the form is saved.
let imageInput = document.getElementById("Image");
let imagePreview = document.getElementById("imagePreview");
let imageHint = document.getElementById("imageHint");

function showPreview() {
    // Get the first chosen file
    let file = imageInput.files[0];

    if (file) {
        imagePreview.src = URL.createObjectURL(file);
        imagePreview.hidden = false;
        imageHint.textContent = file.name + " (click to choose another)";
    }
}

// Some formats, such as TIFF or HEIC, cannot be shown by the browser.
function hidePreview() {
    imagePreview.hidden = true;
}

imageInput.addEventListener("change", showPreview);
imagePreview.addEventListener("error", hidePreview);
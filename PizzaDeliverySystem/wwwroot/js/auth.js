var emailPattern = /^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$/;
var passwordPattern = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,100}$/;
var emailFields = 'input[type="email"], input[name="Email"]';

// Show or hide the password.
function togglePassword() {
    var input = document.getElementById(this.getAttribute("data-target"));
    var text = "Show";
    if (input.type === "password") {
        input.type = "text";
        text = "Hide";
    } else {
        input.type = "password";
    }
    this.textContent = text;
    this.setAttribute("aria-label", text + " password");
}

// Writes the message under the field. An empty message removes the error.
function showError(input, message) {
    var error = document.querySelector('[data-valmsg-for="' + input.name + '"]');
    if (error) {
        error.textContent = message;
        error.classList.toggle("field-validation-error", message !== "");
        error.classList.toggle("field-validation-valid", message === "");
    }
    input.classList.toggle("is-invalid", message !== "");
}

function checkEmail(input) {
    var message = "";
    if (input.value.trim() === "") {
        message = "Email is required.";
    } else if (!emailPattern.test(input.value.trim())) {
        message = "Enter a valid email address (example: name@domain.com).";
    }
    showError(input, message);
    return message === "";
}

function checkPasswords(form) {
    var password = form.querySelector('input[name="Password"]');
    var confirm = form.querySelector('input[name="ConfirmPassword"]');
    var valid = true;

    // The login form does not check how strong the password is.
    if (password && form.id !== "loginForm" && !passwordPattern.test(password.value)) {
        showError(password, "Password must be at least 6 characters and include upper, lower, and a digit.");
        valid = false;
    }

    if (password && confirm) {
        if (confirm.value === password.value) {
            showError(confirm, "");
        } else {
            showError(confirm, "Passwords do not match.");
            valid = false;
        }
    }
    return valid;
}

// Checks the whole form before it is sent.
function checkForm(event) {
    var valid = checkPasswords(this);

    for (var input of this.querySelectorAll(emailFields)) {
        if (!input.readOnly && !checkEmail(input)) {
            valid = false;
        }
    }

    if (!valid) {
        event.preventDefault();
    }
}

function checkOnLeave() {
    checkEmail(this);
}

function checkWhileTyping() {
    if (this.classList.contains("is-invalid")) {
        checkEmail(this);
    }
}

// Connect the functions above to the page.
for (var button of document.querySelectorAll(".password-toggle")) {
    button.addEventListener("click", togglePassword);
}

for (var email of document.querySelectorAll(emailFields)) {
    if (!email.readOnly) {
        email.addEventListener("blur", checkOnLeave);
        email.addEventListener("input", checkWhileTyping);
    }
}

for (var form of document.querySelectorAll("form")) {
    form.addEventListener("submit", checkForm);
}

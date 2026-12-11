let captchaToken = null;

function onCaptchaSuccess(token) {
    captchaToken = token;
}

function formListener(form, apiEndpoint) {
    return async (event) => {
        event.preventDefault();

        const errorElement = document.getElementById("error");
        if (errorElement)
            errorElement.textContent = "";

        const data = Object.fromEntries(new FormData(form).entries());
        data["captchaToken"] = captchaToken;

        try {
            const response = await fetch(apiEndpoint, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(data)
            });

            if (!response.ok) throw new Error(`HTTP error! Status: ${response.status}`);

            document.getElementById("status").textContent = "Success! Redirecting...";
            window.location.href = "/";
        } catch (error) {
            console.error(error);

            if (errorElement)
                errorElement.textContent = `Error: ${error.message}`;
        }
    }
}

const loginForm = document.getElementById("loginForm");
if (loginForm)
    loginForm.addEventListener("submit", formListener(loginForm, "/api/auth/login"));

const registerForm = document.getElementById("registerForm");
if (registerForm)
    registerForm.addEventListener("submit", formListener(registerForm, "/api/auth/register"));
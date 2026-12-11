var captchaToken = null;

function onCaptchaSuccess(token) {
    //document.getElementById("captchaToken").value = token;
    captchaToken = token;
}

function formListener(form, apiEndpoint, jwtElementId) {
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

            const result = await response.text();
            const jwtElement = document.getElementById(jwtElementId);
            if (jwtElement)
                jwtElement.textContent = `JWT: ${result}`;
        } catch (error) {
            console.error(error);

            if (errorElement)
                errorElement.textContent = `Error: ${error.message}`;
        }
    }
}

const loginForm = document.getElementById("loginForm");
if (loginForm)
    loginForm.addEventListener("submit", formListener(loginForm, "/api/auth/login", "jwt"));

const registerForm = document.getElementById("registerForm");
if (registerForm)
    registerForm.addEventListener("submit", formListener(registerForm, "/api/auth/register", "jwt"));
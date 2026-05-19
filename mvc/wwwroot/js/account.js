$(document).ready(function () {
    updateNavbar();
    $('#btnRegister').on('click', function () {

        var email = $('#email').val().trim();
        var password = $('#password').val().trim();

        register(email, password);
    });

    $('#btnLogin').on('click', function () {

        var email = $('#email').val().trim();
        var password = $('#password').val().trim();

        login(email, password);
    });

});

function register(email, password) {

    $.ajax({
        url: 'https://localhost:7145/api/account/register',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            email: email,
            password: password
        }),
        success: function (response) {

            console.log(response);
            alert(response.message);
            updateNavbar();

        },
        error: function (xhr) {

            console.log(xhr.responseText);
            alert('Register failed');

        }
    });
}
function logout() {

    $.post("https://localhost:7145/api/account/logout", function () {

        localStorage.removeItem("token");
        window.location.href = "https://localhost:7068/Product/SearchProduct";
        updateNavbar();

    });
}
function login(email, password) {

    $.ajax({
        url: 'https://localhost:7145/api/account/login',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            email: email,
            password: password
        }),
        success: function (response) {

            console.log(response);
            if (response.success) {
                // 🔥 STORE TOKEN HERE
                localStorage.setItem("token", response.token);
            }
            alert(response.message);
             updateNavbar();

        },
        error: function (xhr) {

            console.log(xhr.responseText);
            alert('Login failed');

        }
    });
}

 
function updateNavbar() {
    var token = localStorage.getItem("token");
     if (token) {
         // user is logged in
         var payload = JSON.parse(atob(token.split('.')[1]));

         // pick what you stored in token
         var email =   payload.email;

         $("#userText").text("Hi " + email);
        $("#welcomeUser").show();
        $("#logoutLink").show();

        $("#loginLink").hide();
        $("#registerLink").hide();
    } else {
        // user is NOT logged in
        $("#welcomeUser").hide();
        $("#logoutLink").hide();

        $("#loginLink").show();
        $("#registerLink").show();
    }
}
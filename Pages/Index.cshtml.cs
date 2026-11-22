@page
@model IndexModel
@{
    ViewData["Title"] = "Главная";
}

<div class="container text-center mt-5">
    <div class="card shadow-lg rounded-4 p-5 mt-4 mx-auto" style="max-width: 600px;">
        <h1 class="display-4 fw-bold text-primary mb-3">Аренда автомобилей</h1>
        <p class="lead text-muted mb-4">Веб-приложение на ASP.NET Core Razor Pages</p>
        <a asp-page="/Cars/Index" class="btn btn-primary btn-lg px-5 shadow-sm">Перейти к автопарку</a>
    </div>
</div>
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name : "default",
    pattern : "{controller=home}/{action=index}" 
               
    );

app.Run();


//Controller: İş mantığını yönetir, gelen isteklere yanıt verir, modeli view'a iletir.
// Action: Controller içinde tanımlı metotlardır, genellikle bir sayfayı veya işlemi temsil eder (örn. Index, About).
// Model: Uygulamadaki veri yapılarıdır, verileri taşır ve iş mantığında kullanılır (örn. Customer, Order).
// View: Kullanıcıya gösterilecek olan arayüzdür, genellikle HTML ile yazılır.
// Razor: ASP.NET Core'da dinamik HTML oluşturmayı sağlayan bir view engine'dir.
// RazorView: Razor syntax'ı ile oluşturulmuş .cshtml dosyasıdır.
// wwwroot: Statik dosyaların (resim, css, js) konduğu klasördür, tarayıcıdan erişilebilir.
// builder.Build(): Uygulamanın yapılandırmasını tamamlar ve WebApplication nesnesini oluşturur.
// app.Run(): Uygulamayı başlatır ve HTTP isteklerini dinlemeye başlar.
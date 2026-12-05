using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DBの接続文字列が取得可能
var configuredConnectionString = builder.Configuration.GetConnectionString("ManabiLogContext") ?? throw new InvalidOperationException("Connection string 'ManabiLogContext' not found.");
// 接続文字列を安全＆簡単に作成・管理するために使う
// ! アプリがどの SQLite ファイルを使うのかわからなくなってしまうから、指定するために以下が必要
var sqlite = new SqliteConnectionStringBuilder(configuredConnectionString);
sqlite.DataSource = Path.GetFullPath(sqlite.DataSource, builder.Environment.ContentRootPath);

// `!`は何？
// Directory.CreateDirectoryでDBを置くディレクトリ（パスは引数で指定したパス）を用意。
Directory.CreateDirectory(Path.GetDirectoryName(sqlite.DataSource)!);

builder.Services.AddDbContext<ManabiLogContext>(options => options.UseSqlite(sqlite.ConnectionString));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();
// ここで静的ファイルを公開しているらしい
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

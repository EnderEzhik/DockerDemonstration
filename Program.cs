using QRCoder;

namespace DockerDemonstration;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        var app = builder.Build();

        app.MapGet("/", () => Results.Content("""
                                                    <html>
                                                        <body>
                                                            <form method="post">
                                                                <input type="text" name="text" placeholder="Enter text or URL" required/>
                                                                <button type="submit">Generate QR Code</button>
                                                            </form>
                                                        </body>
                                                    </html>
                                                    """, "text/html"));

        app.MapPost("/", async (HttpContext context) =>
        {
            var form = await context.Request.ReadFormAsync();
            string inputText = form["text"]!;

            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(inputText, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);
            var qrCodeImage = qrCode.GetGraphic(20);

            return Results.Content($"""
                                     <html>
                                         <body>
                                             <p>Your text: {inputText}</p>
                                             <img src="data:image/png;base64, {Convert.ToBase64String(qrCodeImage)}" alt="QR Code" />
                                             <br />
                                             <a href="/">Back</a>
                                         </body>
                                     </html>
                                     """, "text/html");
        });

        app.Run();
    }
}
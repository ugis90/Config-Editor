using System.Xml.Linq;

namespace ConfigEditor.Models;

public class Account
{
    public int Id { get; set; }
    public int Enabled { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string PasswordType { get; set; } = "plaintext";
}

public class Config
{
    public string Version { get; set; } = string.Empty;
    public string VersionType { get; set; } = "str";
    public List<Account> Accounts { get; set; } = new();
    public long Uptime { get; set; }
    public string UptimeType { get; set; } = "int";

    public static Config LoadFromFile(string path)
    {
        var doc = XDocument.Load(path);
        var root = doc.Root ?? throw new InvalidOperationException("Invalid XML: missing root element.");

        var config = new Config
        {
            Version = root.Element("version")?.Value ?? "",
            VersionType = root.Element("version")?.Attribute("type")?.Value ?? "str",
            Uptime = long.Parse(root.Element("uptime")?.Value ?? "0"),
            UptimeType = root.Element("uptime")?.Attribute("type")?.Value ?? "int"
        };

        var person = root.Element("person");
        if (person != null)
        {
            foreach (var acc in person.Elements("acc"))
            {
                config.Accounts.Add(new Account
                {
                    Id = int.Parse(acc.Attribute("id")?.Value ?? "0"),
                    Enabled = int.Parse(acc.Attribute("enabled")?.Value ?? "0"),
                    UserName = acc.Element("user_name")?.Value ?? "",
                    Password = acc.Element("password")?.Value ?? "",
                    PasswordType = acc.Element("password")?.Attribute("type")?.Value ?? "plaintext"
                });
            }
        }

        return config;
    }

    public void SaveToFile(string path)
    {
        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("config",
                new XElement("version", new XAttribute("type", VersionType), Version),
                new XElement("person",
                    Accounts.Select(a => new XElement("acc",
                        new XAttribute("id", a.Id),
                        new XAttribute("enabled", a.Enabled),
                        new XElement("user_name", a.UserName),
                        new XElement("password", new XAttribute("type", a.PasswordType), a.Password)
                    ))
                ),
                new XElement("uptime", new XAttribute("type", UptimeType), Uptime)
            )
        );

        doc.Save(path);
    }
}

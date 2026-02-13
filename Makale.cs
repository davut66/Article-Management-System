using System.Text.Json.Serialization;

public class Makale
{
    // JSON dosyasından gelen bilgileri burada alıyoruz.
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; }

    [JsonPropertyName("year")]
    public int Year { get; set; }

    [JsonPropertyName("authors")]
    public List<string> Authors { get; set; }

    [JsonPropertyName("referenced_works")]
    public List<string> ReferencedWorkIds { get; set; }

    // Graf için bağlantıları burada kuruyoruz.
    public List<Makale> GidenOklar { get; set; }
    public List<Makale> GelenOklar { get; set; }

    // Görselleştirme için koordinat değişkenleri oluşturuyoruz.
    public int X;
    public int Y;

    public Makale()
    {
        Authors = new List<string>();
        ReferencedWorkIds = new List<string>();
        GidenOklar = new List<Makale>();
        GelenOklar = new List<Makale>();
    }
}

class Paragraph
{
    public int Index { get; set; }
    public string Content { get; set; }

    public Paragraph(int index, string content)
    {
        Index = index;
        Content = content;
    }
}

class Chapter
{
    public int Number { get; set; }
    public string Title { get; set; }
    public List<Paragraph> Paragraphs { get; set; }

    public Chapter(int number, string title)
    {
        Number = number;
        Title = title;
        Paragraphs = new List<Paragraph>();
    }
}

class Book
{
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public List<Chapter> Chapters { get; set; }

    public Book(string isbn, string title, string author)
    {
        ISBN = isbn;
        Title = title;
        Author = author;
        Chapters = new List<Chapter>();
    }
}

class Program
{
    static void Main()
    {
        Book book = new Book("12334567890", "Пример книги", "Иван Иванов");

        Chapter chapter1 = new Chapter(1, "Введение");
        chapter1.Paragraphs.Add(new Paragraph(1, "Первый параграф текста."));
        chapter1.Paragraphs.Add(new Paragraph(2, "Второй параграф текста."));

        book.Chapters.Add(chapter1);

        Console.WriteLine($"Книга: {book.Title}, Автор: {book.Author}, ISBN: {book.ISBN}");
        foreach (var ch in book.Chapters)
        {
            Console.WriteLine($"  Глава {ch.Number}: {ch.Title}");
            foreach (var p in ch.Paragraphs)
            {
                Console.WriteLine($"    [{p.Index}] {p.Content}");
            }
        }
    }
}

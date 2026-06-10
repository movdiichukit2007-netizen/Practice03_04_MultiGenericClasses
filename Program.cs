using System;
using System.Collections.Generic;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Практичне завдання №3,4.");
Console.WriteLine("Тема: Розробка шаблонних класів з декількома аргументами.");
Console.WriteLine();

Console.WriteLine("Завдання 1. KeyValueStore<TKey, TValue>");
KeyValueStore<int, string> products = new();
products.Add(1, "Ноутбук");
products.Add(2, "Мишка");
products.Add(3, "Клавіатура");
Console.WriteLine(products.Get(1));
Console.WriteLine(products.Get(3));

KeyValueStore<string, int> marks = new();
marks.Add("Іван", 10);
marks.Add("Марія", 12);
Console.WriteLine(marks.Get("Марія"));

Console.WriteLine();
Console.WriteLine("Завдання 2. Repository<TEntity, TKey>");
Repository<Student, int> students = new();
students.Add(new Student { Id = 1, Name = "Іван" });
students.Add(new Student { Id = 2, Name = "Марія" });
Console.WriteLine(students.Get(2));
Console.WriteLine("Видалення студента Id=1: " + students.Delete(1));

Repository<Book, string> books = new();
books.Add(new Book { Id = "A-101", Title = "C# для початківців" });
books.Add(new Book { Id = "B-205", Title = "Основи .NET" });
Console.WriteLine(books.Get("A-101"));
Console.WriteLine("Видалення книги B-205: " + books.Delete("B-205"));

class KeyValueStore<TKey, TValue>
{
    private readonly List<KeyValuePair<TKey, TValue>> items = new();

    public void Add(TKey key, TValue value)
    {
        items.Add(new KeyValuePair<TKey, TValue>(key, value));
    }

    public TValue Get(TKey key)
    {
        foreach (KeyValuePair<TKey, TValue> item in items)
        {
            if (item.Key != null && item.Key.Equals(key))
            {
                return item.Value;
            }
        }

        throw new Exception("Елемент з таким ключем не знайдено");
    }
}

public interface IEntity<TKey>
{
    TKey Id { get; set; }
}

public class Repository<TEntity, TKey> where TEntity : IEntity<TKey>
{
    private readonly List<TEntity> items = new();

    public void Add(TEntity entity)
    {
        items.Add(entity);
    }

    public TEntity? Get(TKey id)
    {
        foreach (TEntity item in items)
        {
            if (item.Id != null && item.Id.Equals(id))
            {
                return item;
            }
        }

        return default;
    }

    public bool Delete(TKey id)
    {
        TEntity? entity = Get(id);
        if (entity == null)
        {
            return false;
        }

        return items.Remove(entity);
    }
}

class Student : IEntity<int>
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public override string ToString()
    {
        return $"Студент: Id={Id}, Ім'я={Name}";
    }
}

class Book : IEntity<string>
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";

    public override string ToString()
    {
        return $"Книга: Id={Id}, Назва={Title}";
    }
}

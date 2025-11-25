using System;
using System.IO;

// Заявка
public class Task
{
    public int Priority;      // Важность (1-5)
    public int Id;           // Номер заявки
    public int StartStep;    // Когда добавили
    public int EndStep;      // Когда убрали
}

class Program
{
    static void Main()
    {
        Console.Write("Сколько шагов? ");
        int stepsCount = int.Parse(Console.ReadLine());

        // Очередь где важные заявки обрабатываются первыми
        var queue = new SimplePriorityQueue<Task>((a, b) => b.Priority.CompareTo(a.Priority));

        Random rand = new Random();
        int taskId = 1;
        int maxWait = 0;
        Task longestTask = null;

        using (StreamWriter log = new StreamWriter("log.txt"))
        {
            // Первые N шагов: добавляем и убираем
            for (int step = 1; step <= stepsCount; step++)
            {
                // Добавляем случайное количество заявок
                int addCount = rand.Next(1, 11);
                log.WriteLine($"Шаг {step}: Добавляем {addCount} заявок");

                for (int i = 0; i < addCount; i++)
                {
                    Task newTask = new Task
                    {
                        Priority = rand.Next(1, 6),
                        Id = taskId,
                        StartStep = step
                    };

                    queue.Add(newTask);
                    log.WriteLine($"ADD {newTask.Id} {newTask.Priority} {step}");
                    taskId++;
                }

                // Убираем самую важную заявку
                if (!queue.IsEmpty())
                {
                    Task removed = queue.Poll();
                    removed.EndStep = step;
                    log.WriteLine($"REMOVE {removed.Id} {removed.Priority} {step}");

                    // Считаем время ожидания
                    int wait = removed.EndStep - removed.StartStep;
                    if (wait > maxWait)
                    {
                        maxWait = wait;
                        longestTask = removed;
                    }
                }
            }

            // Продолжаем убирать пока очередь не пуста
            int currentStep = stepsCount + 1;
            while (!queue.IsEmpty())
            {
                log.WriteLine($"Шаг {currentStep}: Только удаление");

                Task removed = queue.Poll();
                removed.EndStep = currentStep;
                log.WriteLine($"REMOVE {removed.Id} {removed.Priority} {currentStep}");

                int wait = removed.EndStep - removed.StartStep;
                if (wait > maxWait)
                {
                    maxWait = wait;
                    longestTask = removed;
                }

                currentStep++;
            }
        }

        // Показываем результаты
        Console.WriteLine("\n=== Результат ===");
        if (longestTask != null)
        {
            Console.WriteLine($"Самое долгое ожидание: {maxWait} шагов");
            Console.WriteLine($"Заявка №{longestTask.Id}");
            Console.WriteLine($"Важность: {longestTask.Priority}");
            Console.WriteLine($"Добавлена: шаг {longestTask.StartStep}");
            Console.WriteLine($"Убрана: шаг {longestTask.EndStep}");
        }

        Console.WriteLine("Всё записано в log.txt");
    }
}

// Простая очередь с приоритетом
public class SimplePriorityQueue<T>
{
    private T[] items;
    private int count;
    private Comparison<T> compare;

    public SimplePriorityQueue(Comparison<T> comp = null)
    {
        items = new T[11];
        count = 0;
        compare = comp ?? Comparer<T>.Default.Compare;
    }

    public void Add(T item)
    {
        // Увеличиваем массив если нужно
        if (count >= items.Length)
        {
            int newSize = (items.Length < 64) ? items.Length * 2 : (int)(items.Length * 1.5);
            Array.Resize(ref items, newSize);
        }

        items[count] = item;
        MoveUp(count);
        count++;
    }

    public T Poll()
    {
        if (count == 0) return default(T);

        T first = items[0];
        RemoveFirst();
        return first;
    }

    public bool IsEmpty()
    {
        return count == 0;
    }

    // Вспомогательные методы
    private void MoveUp(int index)
    {
        T current = items[index];
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;
            T parent = items[parentIndex];

            if (compare(current, parent) >= 0)
                break;

            items[index] = parent;
            index = parentIndex;
        }
        items[index] = current;
    }

    private void MoveDown(int index)
    {
        T current = items[index];
        int half = count / 2;

        while (index < half)
        {
            int leftChild = (index * 2) + 1;
            T left = items[leftChild];
            int rightChild = leftChild + 1;

            if (rightChild < count && compare(items[rightChild], left) < 0)
            {
                leftChild = rightChild;
                left = items[rightChild];
            }

            if (compare(current, left) <= 0)
                break;

            items[index] = left;
            index = leftChild;
        }
        items[index] = current;
    }

    private void RemoveFirst()
    {
        count--;
        if (count > 0)
        {
            items[0] = items[count];
            MoveDown(0);
        }
        items[count] = default(T);
    }
}
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domashna_raztegliv_masiv_29._10
{
    public class ArrayList<T> : IEnumerable<T>
    {
//1. Създаване на класа ArrayList
//2. Отпечатайте броя на елементите и капацитета на масива;
//3. Добавете 6 книги в масива;
//4. Отпечатайте съдържанието на масива; 
//5. След добавяне на елементите отпечатайте техния брой и капацитет;
//6. Премахнете елемент на позиция, въведена от потребителя, като изпишете текста „Remove from list element ….“
//7. Отпечатайте съдържанието на масива след премахнатия елемент;
//8. Отпечатайте броя на елементите и капацитета на масива.

//9. Заменете стойността на един от елементите с нова стойност, която потребителя въвежда.
//10. Отпечатайте съдържанието на масива със заменения елемент.
//11. Извлечете елемент на масива по индекс, въведен от потребителя.
//12. Съхранете проекта и го изпратете на вашия преподавател.

        private const int INTIAL_SIZE = 2;
        private T[] items;
        private int length;
        public int Length
        {
            get { return this.length; }
            private set { this.length = value; }
        }
        // Капацитет на масива
        private int capacity;
        public int Capacity
        {
            get { return this.capacity; }
            private set { this.capacity = value; }
        }

        // Добавяне на елементи
        public void Add(T item)
        {
            if (capacity == length)
            {
                capacity *= 2;
                T[] temp = items;
                items = new T[capacity];
                for (int i = 0; i < temp.Length; i++)
                {
                    items[i] = temp[i];
                    items[length] = item;
                }

                length++;

            }
            else
            {
                items[length] = item;
                length++;
            }
        }
        // Конструктор
        public ArrayList(int size = INTIAL_SIZE)
        {
            this.capacity = size;
            this.length = 0;
            this.items = new T[size];
        }
        // Итератор - достъп до елементите на масива по индекс
        private T this[int index]
        {
            get
            {
                OutOfRange(index);
                return this.items[index];

            }
            set
            {
                OutOfRange(index);
                this.items[index] = value;
                this.length++;
            }
        }
      
        //Метод Get от тип T, който Връща елемента на идекса
        public T Get(int index)
        {
            OutOfRange(index);
            return items[index];
        }
        // Промяна на елемент(променя елемента от масива)
        public void Set(int index, T item)
        {
            OutOfRange(index);
            items[index] = item;
        }
        // Премахване
        public T RemoveAt(int index)
        {
            OutOfRange(index);
            var temp = items[index];
            items = items.Take(index).Concat(items.Skip(index + 1)).ToArray();
            length--;
            return temp;
        }
        // метод, който проверка дали сме в границите
        private void OutOfRange(int index)
        {
            if (index < 0 || index > length)
                throw new IndexOutOfRangeException();
        }
        public IEnumerator<T> GetEnumerator()
        {
            throw new NotImplementedException();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            throw new NotImplementedException();
        }
    }
}

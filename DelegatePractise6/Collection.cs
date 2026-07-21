using System;
using System.Collections.Generic;
using System.Text;

namespace DelegatePractise6
{
    internal class Collection
    {
        private List<int> numbers;

        public Collection()
        {
            numbers = new List<int>();
        }

        public event EventHandler<string> CollectionChanged;

        public void Add(int number)
        {
            numbers.Add(number);
            CollectionChanged?.Invoke(this, "Number added");
        }

        public void Delete(int number)
        {
            if (numbers.Remove(number))
            {
                CollectionChanged?.Invoke(this, "Number removed");
            }
        }

        public void Edit(int oldNumber, int newNumber)
        {
            int index = numbers.IndexOf(oldNumber);
            if (index != -1)
            {
                numbers[index] = newNumber;
                CollectionChanged?.Invoke(this, "Number edited");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandPattern.Core.Commands
{
    public class AddStockCommand : ICommand
    {
        private readonly Product product;  // the product is not changing, so we can use readonly
        private readonly int quantity;

        public AddStockCommand(Product product, int quantity)
        {
            this.product = product;
            this.quantity = quantity;
        }
        public void Execute()
        {
            product.AddStock(quantity);
        }

        public void Undo()
        {
            product.AddStock(quantity * -1); // undoing the add stock command by removing the same quantity
        }
    }
}

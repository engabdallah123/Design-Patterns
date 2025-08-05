using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandPattern.Core.Commands
{
    public class AddProductCommand : ICommand
    {
        public Order Order {  get; set; } // becuse the ordrer is changing
        private readonly Product product;
        private readonly int quantity;

        public AddProductCommand(Order order,Product product,int quantity)
        {
             Order = order;
            this.product = product;
            this.quantity = quantity;
        }
        public void Execute()
        {
           Order.AddProduct(product, quantity);
        }

        public void Undo()
        {
            Order.RemoveProduct(Order.Lines.Count - 1); // remove last product added
        }
    }
}

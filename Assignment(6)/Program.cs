using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_6_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1(Theoretical Questions)
            //When a DeliveryAddress variable is copied into another variable, a new independent copy is created because structs are value types. Modifying the copied variable does not affect the original variable.
            //When a Customer variable is copied into another variable, both variables reference the same object because classes are reference types. Modifying the object through one variable affects the other variable.
            #endregion

            #region Question 2(Theoretical Questions)
            //1.All fields are public, so anyone can access and modify them directly.
            //2.There is no validation to prevent invalid values (e.g., negative Weight or DeliveryFee).
            //3.The data is not protected, which violates the Encapsulation principle.
            //4.The struct cannot control how its data is modified.
            //b) How can private fields and public properties improve this design?
            //Private fields hide the internal data from direct access, while public properties provide controlled access.Properties can also apply validation before assigning values, ensuring that only valid data is stored.
            #endregion


        }
    }
}

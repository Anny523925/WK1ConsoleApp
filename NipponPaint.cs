public class NipponPaint : PaintProduct // implements  --- JAVA
{
    public override decimal GetMaxDiscount(int rate, bool isOverridable)
    {
         if (!isOverridable)
        {
            if (rate < 10)
            {
                return rate * ProductPrice;
            }

            throw new Exception();
        }

        return rate * ProductPrice;
    }
}
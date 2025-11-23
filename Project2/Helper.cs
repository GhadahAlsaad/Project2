namespace Project2
{
    public static class Helper
    {
        private static int IdCounter = 1000;

        public static int GenerateId()
        {
            return IdCounter++;
        }
    }
}

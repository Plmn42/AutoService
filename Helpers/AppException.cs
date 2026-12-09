namespace AutoService.Helpers
{
    // Грешка с ясно съобщение за потребителя (валидация, бизнес правила).
    // Формите я хващат и показват текста ѝ в MessageBox.
    public class AppException : Exception
    {
        public AppException(string message) : base(message)
        {
        }
    }
}

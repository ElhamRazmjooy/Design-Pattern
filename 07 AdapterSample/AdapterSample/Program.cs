var gateWay = new MellatAdapter(new MellatBankApi());
gateWay.Pay(450000);
public interface IPaymentGateway
{
    void Pay(decimal amount);
}
public class MellatBankApi
{
    public void MakePayment(decimal money) => Console.WriteLine($"Payment of {money} was successful.");
}
public class MellatAdapter : IPaymentGateway
{
    private readonly MellatBankApi _bankApi;

    public MellatAdapter(MellatBankApi bankApi) => _bankApi=bankApi;

    public void Pay(decimal amount) => _bankApi.MakePayment(amount);
}
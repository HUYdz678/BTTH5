using System;

class TienDien
{
    protected string hoTen = string.Empty;
    protected string diaChi = string.Empty;
    protected int soTruoc;
    protected int soNay;

    public TienDien() { }

    public TienDien(string hoTen, string diaChi, int soTruoc, int soNay)
    {
        this.hoTen = hoTen ?? string.Empty;
        this.diaChi = diaChi ?? string.Empty;
        this.soTruoc = soTruoc;
        this.soNay = Math.Max(soTruoc, soNay);
    }

    public int SoDienDaDung => soNay - soTruoc;

    public virtual void Nhap()
    {
        Console.Write("Nhap ho ten chu ho: ");
        hoTen = Console.ReadLine() ?? string.Empty;
        Console.Write("Nhap dia chi: ");
        diaChi = Console.ReadLine() ?? string.Empty;
        Console.Write("Nhap so cong to thang truoc: ");
        soTruoc = int.Parse(Console.ReadLine()!);
        do
        {
            Console.Write("Nhap so cong to thang nay (>= thang truoc): ");
            soNay = int.Parse(Console.ReadLine()!);
        } while (soNay < soTruoc);
    }

    public virtual void Hien() =>
        Console.WriteLine($"Chu ho: {hoTen} | Dia chi: {diaChi} | Da dung: {SoDienDaDung} kWh | Tien dien: {TinhTien()} VND");

    public virtual double TinhTien() => SoDienDaDung * 500;
}

class TienDienMoi : TienDien
{
    private int dinhMuc;

    public TienDienMoi() => dinhMuc = 100;

    public TienDienMoi(string hoTen, string diaChi, int soTruoc, int soNay, int dinhMuc)
        : base(hoTen, diaChi, soTruoc, soNay)
    {
        this.dinhMuc = Math.Max(0, dinhMuc);
    }

    public override void Nhap()
    {
        base.Nhap();
        do
        {
            Console.Write("Nhap dinh muc dien (>= 0): ");
            dinhMuc = int.Parse(Console.ReadLine()!);
        } while (dinhMuc < 0);
    }

    public override void Hien() =>
        Console.WriteLine($"Chu ho: {hoTen} | Dia chi: {diaChi} | Dinh muc: {dinhMuc} | Da dung: {SoDienDaDung} kWh | Tien dien: {TinhTien()} VND");

    public override double TinhTien()
    {
        int soDung = SoDienDaDung;
        return soDung <= dinhMuc ? soDung * 500 : dinhMuc * 500 + (soDung - dinhMuc) * 600;
    }
}

class Program
{
    static void Main()
    {
        TienDienMoi td = new TienDienMoi();
        td.Nhap();
        td.Hien();
    }
}
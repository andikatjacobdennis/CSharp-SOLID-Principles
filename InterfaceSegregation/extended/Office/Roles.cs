// Roles.cs: one small interface for each job a machine can do
interface IPrinter
{
    void Print(string document);
}

interface IScanner
{
    void Scan(string document);
}

interface IFax
{
    void Fax(string document, string number);
}


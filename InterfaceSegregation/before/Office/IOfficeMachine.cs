// IOfficeMachine.cs: everything an office machine might do
interface IOfficeMachine
{
    void Print(string document);
    void Scan(string document);
    void Fax(string document, string number);
}


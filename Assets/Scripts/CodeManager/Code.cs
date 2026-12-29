using System.Collections.Generic;

public class Code 
{
    private List<int> _codeList;
   
    public List<int> CodeList => _codeList;

    public Code() 
    {
        _codeList = new List<int>();
    }

    public void ClearCode()
    {
        _codeList.Clear();
    }
}
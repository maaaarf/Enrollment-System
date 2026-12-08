using System;

namespace Enrollment_System;

public class FrontEnd
{
    public StackADT<Action> Stack = new StackADT<Action>();
    public AccountManager Accounts = new AccountManager(2);
    public List<Student> Students = new List<Student>();

}

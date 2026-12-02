OIL CHANGE REMINDER (WinForms, C#, .NET 10, Visual Studio 2026)
=========================================

HOW TO OPEN
1. Install Visual Studio 2026 with the ".NET desktop development" workload.
2. Unzip this folder.
3. Double-click OilChangeReminder.csproj (or open the .sln).
4. Press F5 to run.

LOGIN
Username: admin
Password: 1234
(Change them at the top of frmLogin.cs)

FILES
Program.cs            - starts Login, then Main, and handles Logout
frmLogin.cs           - login logic
frmLogin.Designer.cs  - login layout (controls and positions)
frmMain.cs            - status logic, save, delete, history
frmMain.Designer.cs   - main layout (controls and positions)

DATA
Saved oil changes go to oilrecords.csv, created next to the .exe
(bin\Debug\net10.0-windows\).

RULES USED
Next due = last oil change km + 1500
Remaining <= 0    -> OVERDUE (red)
Remaining <= 300  -> DUE SOON (yellow)
Otherwise         -> GOOD (green)

IF YOU ONLY HAVE .NET FRAMEWORK
Create a new "Windows Forms App (.NET Framework)" project, then copy the
contents of the .cs files into it and set Program.cs to start frmLogin.

Set WshShell = CreateObject("WScript.Shell")
exePath = "C:\Users\SRIDHAR V\Downloads\HMS_CONSOLE_APPLICATION_REFINED_NAV_VALIDATION\HMS_CONSOLE_APPLICATION_REFINED_NAV_VALIDATION\HospitalManagementSystem\bin\Debug\net10.0\HospitalManagementSystem.exe"

Sub KillApp()
    On Error Resume Next
    WshShell.Run "taskkill /f /im HospitalManagementSystem.exe", 0, True
    On Error GoTo 0
End Sub

Sub WaitAndActivate()
    WScript.Sleep 3000
    For retry = 1 To 15
        If WshShell.AppActivate("Hospital Management System") Then Exit For
        WScript.Sleep 2000
    Next
    WScript.Sleep 1500
End Sub

Sub SendDown(n)
    For i = 1 To n
        WshShell.SendKeys "{DOWN}"
        WScript.Sleep 150
    Next
End Sub

Sub TypeText(text)
    WshShell.SendKeys text
    WScript.Sleep 300
End Sub

Sub PressEnter()
    WshShell.SendKeys "~"
    WScript.Sleep 1000
End Sub

' ====== TEST 1: Invalid Login ======
KillApp
WScript.Sleep 2000

WshShell.Run exePath, 1, False
WScript.Sleep 20000
WaitAndActivate

WScript.Echo "=== TEST 1: Invalid Login ==="
' Select "System Administrator" from root (first option - just Enter)
PressEnter
WScript.Sleep 3000
WaitAndActivate

' Type invalid username
TypeText "nonexistent_user"
PressEnter
WScript.Sleep 2000
WaitAndActivate

' Type invalid password
TypeText "wrong_password"
PressEnter
WScript.Sleep 2000
WaitAndActivate

' Select "Yes" in confirm prompt
SendDown 1
PressEnter
WScript.Sleep 3000
WaitAndActivate

' Should see error "Invalid credentials." then Pause
' Press Enter to dismiss pause
PressEnter
WScript.Sleep 2000
WaitAndActivate

' Now back at root menu - select Exit Application
SendDown 3
PressEnter
WScript.Sleep 2000

' Check exit
WScript.Echo "Test 1 complete (invalid login)"

' ====== TEST 2: Patient Portal - Back button ======
KillApp
WScript.Sleep 2000

WshShell.Run exePath, 1, False
WScript.Sleep 20000
WaitAndActivate

WScript.Echo "=== TEST 2: Patient Portal Back ==="
' Select "Patient" from root (3rd option - 2 down + Enter)
SendDown 2
PressEnter
WScript.Sleep 3000
WaitAndActivate

' Patient Portal shows: Login, Register
' Type "0" to go back to root menu
TypeText "0"
PressEnter
WScript.Sleep 2000
WaitAndActivate

' Now back at root - select Exit Application
SendDown 3
PressEnter
WScript.Sleep 2000

WScript.Echo "Test 2 complete (back navigation)"

' ====== TEST 3: Doctor Login + Profile View ======
KillApp
WScript.Sleep 2000

WshShell.Run exePath, 1, False
WScript.Sleep 20000
WaitAndActivate

WScript.Echo "=== TEST 3: Doctor Login ==="
' Select "Doctor" from root (2nd option - 1 down + Enter)
SendDown 1
PressEnter
WScript.Sleep 3000
WaitAndActivate

' Type doctor username
TypeText "dr_arvind"
PressEnter
WScript.Sleep 2000
WaitAndActivate

' Type password
TypeText "Doctor@123"
PressEnter
WScript.Sleep 2000
WaitAndActivate

' Confirm - select Yes
SendDown 1
PressEnter
WScript.Sleep 5000
WaitAndActivate

' Should be on Doctor Dashboard now
' Select "My Profile" (first option - just Enter)
PressEnter
WScript.Sleep 3000
WaitAndActivate

' Should see profile - press Enter for Pause
PressEnter
WScript.Sleep 2000
WaitAndActivate

' Back at Doctor Dashboard - select Logout (option 7 - 6 down + Enter)
SendDown 6
PressEnter
WScript.Sleep 2000
WaitAndActivate

' Confirm logout - Yes
SendDown 1
PressEnter
WScript.Sleep 2000
WaitAndActivate

' Root menu - Exit
SendDown 3
PressEnter
WScript.Sleep 2000

WScript.Echo "Test 3 complete (doctor login + profile)"

KillApp
WScript.Sleep 1000
WScript.Echo "ALL TESTS COMPLETE"

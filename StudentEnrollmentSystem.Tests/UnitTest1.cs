
    using Microsoft.Playwright;
    using Microsoft.Playwright.NUnit;
    using NUnit.Framework;

    namespace StudentEnrollmentSystem.Tests;

    [TestFixture]
    public class ScheduleTests : PageTest
    {
    [Order(1)]
    [Test]
        public async Task TC001_CreateClassSchedule()
        {
            string username = Environment.GetEnvironmentVariable("ADMIN_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD")!;

            Assert.That(username, Is.Not.Null.And.Not.Empty);
            Assert.That(password, Is.Not.Null.And.Not.Empty);

            // 1. Open login page
            await Page.GotoAsync("https://localhost:44333/Login");

            // 2. Sign in as admin (prerequisite only)
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();

            // 3. Verify Admin page is accessible
            await Page.WaitForTimeoutAsync(2000);
            TestContext.Out.WriteLine("Current URL: " + Page.Url);
            TestContext.Out.WriteLine("Page title: " + await Page.TitleAsync());

            // 4. Fill out the class schedule form
            await Page.Locator("#txtCourseCode").FillAsync("AUTO101");
            await Page.Locator("#txtCourseTitle").FillAsync("Automated Testing Course");
            await Page.Locator("#txtScheduleTime").FillAsync("MWF 1:00 PM - 2:00 PM");
            await Page.Locator("#txtRoom").FillAsync("Lab 399");
            await Page.Locator("#txtUnits").FillAsync("3");
            await Page.Locator("#txtCapacity").FillAsync("30");

            // 5. Select teacher
            await Page.Locator("#ddlTeachers").SelectOptionAsync(
                new SelectOptionValue { Label = "Test Teacher" });

            // 6. Save schedule
            await Page.Locator("#btnSaveSchedule").ClickAsync();

            // 7. Verify saved schedule appears in the table
            var createdRow = Page.Locator("#gvSchedules tr")
        .Filter(new() { HasText = "AUTO101" });

            await Expect(createdRow).ToContainTextAsync("AUTO101");
            await Expect(createdRow).ToContainTextAsync("Lab 399");

            TestContext.WriteLine("TC-001 passed: AUTO101 was created successfully.");
        }

    [Order(2)]
    [Test]
        public async Task TC002_UpdateClassSchedule()
        {
            string username = Environment.GetEnvironmentVariable("ADMIN_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD")!;

            // Open login page
            await Page.GotoAsync("https://localhost:44333/Login");

            // Sign in as administrator
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();

            await Page.WaitForTimeoutAsync(2000);

            // Find AUTO101 and click its Edit button
            var scheduleRow = Page.Locator("#gvSchedules tr")
                .Filter(new() { HasText = "AUTO101" });

            await scheduleRow.Locator("a")
        .Filter(new() { HasText = "Edit" })
        .ClickAsync();

            await Expect(Page.Locator("#txtRoom"))
        .ToHaveValueAsync("Lab 399");

            // Change the room
            await Page.Locator("#txtRoom").FillAsync("Lab 305");

            // Save the updated schedule
            await Page.Locator("#btnSaveSchedule").ClickAsync();

            // Verify the updated room
            var updatedRow = Page.Locator("#gvSchedules tr")
        .Filter(new() { HasText = "AUTO101" });

            await Expect(updatedRow).ToContainTextAsync("Lab 305");

            TestContext.Out.WriteLine(
                "TC-002 passed: AUTO101 room updated to Lab 305."
            );
        }

    [Order(3)]
    [Test]
        public async Task TC003_DeleteClassSchedule()
        {
            string username = Environment.GetEnvironmentVariable("ADMIN_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD")!;

            // Open login page
            await Page.GotoAsync("https://localhost:44333/Login");

            // Sign in as administrator
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();

            await Page.WaitForTimeoutAsync(2000);

            // Locate AUTO101
            var scheduleRow = Page.Locator("#gvSchedules tr")
                .Filter(new() { HasText = "AUTO101" });

            // Handle the delete confirmation dialog
            Page.Dialog += async (_, dialog) => await dialog.AcceptAsync();

            // Click Delete inside the AUTO101 row
            await scheduleRow.Locator("a")
                .Filter(new() { HasText = "Delete" })
                .ClickAsync();

            // Verify AUTO101 no longer exists
            await Expect(
                Page.Locator("#gvSchedules")
            ).Not.ToContainTextAsync("AUTO101");

            TestContext.Out.WriteLine(
                "TC-003 passed: AUTO101 was deleted successfully."
            );
        }


        [Order(4)]
        [Test]
        public async Task TC004_EnrollStudentInClass()
        {
            string username = Environment.GetEnvironmentVariable("ADMIN_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD")!;

            // Open login page
            await Page.GotoAsync("https://localhost:44333/Login");

            // Sign in as administrator
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();

            await Page.WaitForTimeoutAsync(2000);

            // Select capacity_test student (User ID: 4)
            await Page.Locator("#ddlStudents")
                .SelectOptionAsync("4");

        // Select IT101 class (Schedule ID: 1)
        await Page.Locator("#ddlEnrollSchedule")
            .SelectOptionAsync("1");

        // Enroll student
        await Page.Locator("#btnEnrollStudent").ClickAsync();

            // Verify successful enrollment
            await Expect(Page.Locator("#lblEnrollMsg"))
                .ToContainTextAsync("Student enrolled and class slot updated.");

            await Expect(Page.Locator("#gvEnrollments"))
                .ToContainTextAsync("Capacity Test Student");

            TestContext.Out.WriteLine(
                "TC-004 passed: Student successfully enrolled in IT101."
            );
        }


        [Order(5)]
        [Test]
        public async Task TC005_PreventDuplicateEnrollment()
        {
            string username = Environment.GetEnvironmentVariable("ADMIN_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            // Select the already-enrolled student and class
            await Page.Locator("#ddlStudents").SelectOptionAsync("4");
        await Page.Locator("#ddlEnrollSchedule").SelectOptionAsync("1");

        // Attempt duplicate enrollment
        await Page.Locator("#btnEnrollStudent").ClickAsync();

            // Verify that the system rejects the duplicate
            await Expect(Page.Locator("#lblEnrollMsg"))
                .ToContainTextAsync("Student is already enrolled in this class.");

            TestContext.Out.WriteLine(
                "TC-005 passed: Duplicate enrollment was successfully prevented."
            );
        }

    
    [Order(6)]
    [Test]
    public async Task TC006_EnrollStudentInAnotherClass()
    {
        string username = Environment.GetEnvironmentVariable("ADMIN_USERNAME")!;
        string password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD")!;

        await Page.GotoAsync("https://localhost:44333/Login");
        await Page.Locator("#txtUsername").FillAsync(username);
        await Page.Locator("#txtPassword").FillAsync(password);
        await Page.Locator("#btnLogin").ClickAsync();
        await Page.WaitForTimeoutAsync(2000);

        // Select capacity_test and the new AUTO102 class
        await Page.Locator("#ddlStudents").SelectOptionAsync("4");
        await Page.Locator("#ddlEnrollSchedule").SelectOptionAsync("14");

        await Page.Locator("#btnEnrollStudent").ClickAsync();

        await Expect(Page.Locator("#lblEnrollMsg"))
            .ToContainTextAsync("Student enrolled and class slot updated.");

        await Expect(Page.Locator("#gvEnrollments"))
            .ToContainTextAsync("AUTO102");

        TestContext.Out.WriteLine(
            "TC-006 passed: Student successfully enrolled in another class."
        );
    }


        [Order(7)]
        [Test]
        public async Task TC007_PreventDuplicateEnrollmentInIT102()
        {
            string username = Environment.GetEnvironmentVariable("ADMIN_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            // Select capacity_test and IT102
            await Page.Locator("#ddlStudents").SelectOptionAsync("4");
            await Page.Locator("#ddlEnrollSchedule").SelectOptionAsync("5");

            // Attempt duplicate enrollment
            await Page.Locator("#btnEnrollStudent").ClickAsync();

            // Verify duplicate enrollment is rejected
            await Expect(Page.Locator("#lblEnrollMsg"))
                .ToContainTextAsync("Student is already enrolled in this class.");

            TestContext.Out.WriteLine(
                "TC-007 passed: Duplicate enrollment in IT102 was prevented."
            );
        }


        [Order(8)]
        [Test]
        public async Task TC008_RejectEnrollmentWhenClassIsFull()
        {
            string username = Environment.GetEnvironmentVariable("ADMIN_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            var scheduleRow = Page.Locator("#gvSchedules tr")
        .Filter(new() { HasText = "AUTO102" });

            await scheduleRow.Locator("a")
                .Filter(new() { HasText = "Edit" })
                .ClickAsync();

        await Expect(Page.Locator("#txtCourseCode")).ToHaveValueAsync("AUTO102");
        await Page.Locator("#btnSaveSchedule").ClickAsync();
            await Page.WaitForTimeoutAsync(1000);

            // Select student1 and the full AUTO102 class
            await Page.Locator("#ddlStudents").SelectOptionAsync("1");
            await Page.Locator("#ddlEnrollSchedule").SelectOptionAsync("14");

            await Page.Locator("#btnEnrollStudent").ClickAsync();

            // Verify that enrollment is rejected
            await Expect(Page.Locator("#lblEnrollMsg"))
                .ToContainTextAsync("Class has reached full capacity. Rolled back.");

            TestContext.Out.WriteLine(
                "TC-008 passed: Enrollment in a full class was rejected."
            );
        }


        [Order(9)]
        [Test]
        public async Task TC009_EnrollStudentAfterCapacityBecomesAvailable()
        {
            string username = Environment.GetEnvironmentVariable("ADMIN_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            var scheduleRow = Page.Locator("#gvSchedules tr")
        .Filter(new() { HasText = "AUTO102" });

            await scheduleRow.Locator("a")
                .Filter(new() { HasText = "Edit" })
                .ClickAsync();


        await Expect(Page.Locator("#txtCourseCode"))
.ToHaveValueAsync("AUTO102");
        await Page.Locator("#txtCapacity").FillAsync("10");
            await Page.Locator("#btnSaveSchedule").ClickAsync();
            await Page.WaitForTimeoutAsync(1000);

            // Select student1 and AUTO102
            await Page.Locator("#ddlStudents").SelectOptionAsync("1");
            await Page.Locator("#ddlEnrollSchedule").SelectOptionAsync("14");

            await Page.Locator("#btnEnrollStudent").ClickAsync();

            // Verify successful enrollment
            await Expect(Page.Locator("#lblEnrollMsg"))
                .ToContainTextAsync("Student enrolled and class slot updated.");

            await Expect(Page.Locator("#gvEnrollments"))
                .ToContainTextAsync("AUTO102");

            TestContext.Out.WriteLine(
                "TC-009 passed: Student enrolled after class capacity became available."
            );
        }


        [Order(10)]
        [Test]
        public async Task TC010_VerifyEnrollmentCount()
        {
            string username = Environment.GetEnvironmentVariable("ADMIN_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            // Verify AUTO102 displays the correct enrollment count
            var scheduleRow = Page.Locator("#gvSchedules tr")
                .Filter(new() { HasText = "AUTO102" });

            await Expect(scheduleRow).ToContainTextAsync("2");

            TestContext.Out.WriteLine(
                "TC-010 passed: Enrollment count is displayed correctly."
            );
        }


        [Order(11)]
        [Test]
        public async Task TC011_ViewStudentStudyLoad()
        {
            string username = "student1";
            string password = Environment.GetEnvironmentVariable("STUDENT_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            // Verify IT101 appears in the student's study load
            await Expect(Page.Locator("body"))
                .ToContainTextAsync("IT101");

            await Expect(Page.Locator("body"))
                .ToContainTextAsync("Introduction to Programming");

            TestContext.Out.WriteLine(
                "TC-011 passed: Student study load displayed correctly."
            );
        }


        [Order(12)]
        [Test]
        public async Task TC012_ViewMultipleEnrolledClasses()
        {
            string username = "student1";
            string password = Environment.GetEnvironmentVariable("STUDENT_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            await Expect(Page.Locator("body"))
                .ToContainTextAsync("IT101");

            await Expect(Page.Locator("body"))
                .ToContainTextAsync("IT102");

            TestContext.Out.WriteLine(
                "TC-012 passed: Multiple enrolled classes displayed correctly."
            );
        }


        [Order(13)]
        [Test]
        public async Task TC013_ViewNewlyEnrolledStudentStudyLoad()
        {
            string username = "capacity_test";
            string password = Environment.GetEnvironmentVariable("CAPACITY_STUDENT_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            await Expect(Page.Locator("body"))
                .ToContainTextAsync("IT102");

            await Expect(Page.Locator("body"))
                .ToContainTextAsync("Data Structures");

            TestContext.Out.WriteLine(
                "TC-013 passed: Newly enrolled student's study load displayed correctly."
            );
        }



        [Order(14)]
        [Test]
        public async Task TC014_PostClassActivity()
        {
            string username = Environment.GetEnvironmentVariable("TEACHER_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("TEACHER_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            await Page.Locator("#ddlActivityClass").SelectOptionAsync("1");
            await Page.Locator("#txtActTitle").FillAsync("Automation Activity TC014");
            await Page.Locator("#txtDueDate").FillAsync("2027-01-15");
            await Page.Locator("#txtMaxScore").FillAsync("100");
            await Page.Locator("#txtActDesc").FillAsync("Automated activity posting test.");

            await Page.Locator("#btnPostActivity").ClickAsync();

            await Expect(Page.Locator("#lblActMsg"))
                .ToContainTextAsync("Activity posted");

            await Expect(Page.Locator("#gvActivities"))
                .ToContainTextAsync("Automation Activity TC014");

            TestContext.Out.WriteLine(
                "TC-014 passed: Class activity posted successfully."
            );
        }


        [Order(15)]
        [Test]
        public async Task TC015_RejectActivityWithoutTitle()
        {
            string username = Environment.GetEnvironmentVariable("TEACHER_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("TEACHER_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            await Page.Locator("#ddlActivityClass").SelectOptionAsync("1");
            await Page.Locator("#txtActTitle").FillAsync("");
            await Page.Locator("#txtDueDate").FillAsync("2027-01-20");
            await Page.Locator("#txtMaxScore").FillAsync("100");
            await Page.Locator("#txtActDesc").FillAsync("Testing blank activity title.");

            await Page.Locator("#btnPostActivity").ClickAsync();

            await Expect(Page.Locator("#lblActMsg"))
                .ToContainTextAsync("Please enter a valid title, due date, and max score.");

            TestContext.Out.WriteLine(
                "TC-015 passed: Activity without a title was rejected."
            );
        }


        [Order(16)]
        [Test]
        public async Task TC016_RejectActivityWithoutDueDate()
        {
            string username = Environment.GetEnvironmentVariable("TEACHER_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("TEACHER_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            await Page.Locator("#ddlActivityClass").SelectOptionAsync("1");
            await Page.Locator("#txtActTitle").FillAsync("TC016 Blank Due Date Test");
            await Page.Locator("#txtDueDate").FillAsync("");
            await Page.Locator("#txtMaxScore").FillAsync("100");
            await Page.Locator("#txtActDesc").FillAsync("Testing blank due date.");

            await Page.Locator("#btnPostActivity").ClickAsync();

            await Expect(Page.Locator("#lblActMsg"))
                .ToContainTextAsync("Please enter a valid title, due date, and max score.");

            TestContext.Out.WriteLine(
                "TC-016 passed: Activity without a due date was rejected."
            );
        }


        [Order(17)]
        [Test]
        public async Task TC017_RejectActivityWithZeroMaxScore()
        {
            string username = Environment.GetEnvironmentVariable("TEACHER_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("TEACHER_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            await Page.Locator("#ddlActivityClass").SelectOptionAsync("1");
            await Page.Locator("#txtActTitle").FillAsync("TC017 Zero Score Test");
            await Page.Locator("#txtDueDate").FillAsync("2027-01-25");
            await Page.Locator("#txtMaxScore").FillAsync("0");
            await Page.Locator("#txtActDesc").FillAsync("Testing zero maximum score.");

            await Page.Locator("#btnPostActivity").ClickAsync();

            await Expect(Page.Locator("#lblActMsg"))
                .ToContainTextAsync("Please enter a valid title, due date, and max score.");

            TestContext.Out.WriteLine(
                "TC-017 passed: Activity with zero maximum score was rejected."
            );
        }


        [Order(18)]
        [Test]
        public async Task TC018_PostActivityForIT102()
        {
            string username = Environment.GetEnvironmentVariable("TEACHER_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("TEACHER_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            await Page.Locator("#ddlActivityClass").SelectOptionAsync("5");
            await Page.Locator("#txtActTitle").FillAsync("Automation Activity TC018 IT102");
            await Page.Locator("#txtDueDate").FillAsync("2027-01-25");
            await Page.Locator("#txtMaxScore").FillAsync("100");
            await Page.Locator("#txtActDesc").FillAsync("Practice basic data structures.");

            await Page.Locator("#btnPostActivity").ClickAsync();

            await Expect(Page.Locator("#lblActMsg"))
                .ToContainTextAsync("Activity posted");

            await Expect(Page.Locator("#gvActivities"))
                .ToContainTextAsync("Automation Activity TC018 IT102");

            TestContext.Out.WriteLine(
                "TC-018 passed: Activity posted successfully for IT102."
            );
        }


        [Order(19)]
        [Test]
        public async Task TC019_ViewActivitiesFromMultipleClasses()
        {
            string username = Environment.GetEnvironmentVariable("STUDENT_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("STUDENT_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            await Expect(Page.Locator("body"))
                .ToContainTextAsync("Automation Activity TC014");

            await Expect(Page.Locator("body"))
                .ToContainTextAsync("Automation Activity TC018 IT102");

            TestContext.Out.WriteLine(
                "TC-019 passed: Activities from IT101 and IT102 are visible."
            );
        }


        [Order(20)]
        [Test]
        public async Task TC020_VerifyActivityDetails()
        {
            string username = Environment.GetEnvironmentVariable("STUDENT_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("STUDENT_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            var activityRow = Page.Locator("#gvActivities tr")
        .Filter(new() { HasText = "Automation Activity TC018 IT102" })
        .First;

            await Expect(activityRow).ToContainTextAsync("IT102");
            await Expect(activityRow).ToContainTextAsync("Practice basic data structures.");
            await Expect(activityRow).ToContainTextAsync("2027-01-25");
            await Expect(activityRow).ToContainTextAsync("100");

            TestContext.Out.WriteLine(
                "TC-020 passed: Activity details are displayed correctly."
            );
        }


        [Order(21)]
        [Test]
        public async Task TC021_PostActivityWithBlankDescription()
        {
            string username = Environment.GetEnvironmentVariable("TEACHER_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("TEACHER_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            await Page.Locator("#ddlActivityClass").SelectOptionAsync("1");
            await Page.Locator("#txtActTitle").FillAsync("TC021 Blank Description Test");
            await Page.Locator("#txtDueDate").FillAsync("2027-01-28");
            await Page.Locator("#txtMaxScore").FillAsync("50");
            await Page.Locator("#txtActDesc").FillAsync("");

            await Page.Locator("#btnPostActivity").ClickAsync();

            await Expect(Page.Locator("#lblActMsg"))
                .ToContainTextAsync("Activity posted");

            await Expect(Page.Locator("#gvActivities"))
                .ToContainTextAsync("TC021 Blank Description Test");

            TestContext.Out.WriteLine(
                "TC-021 passed: Activity with a blank description was posted."
            );
        }


        [Order(22)]
        [Test]
        public async Task TC022_SaveStudentGrades()
        {
            string username = Environment.GetEnvironmentVariable("TEACHER_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("TEACHER_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            await Page.Locator("#ddlGradeClass").SelectOptionAsync("5");
            await Page.WaitForTimeoutAsync(1000);

            await Page.Locator("#ddlClassStudents").SelectOptionAsync("4");
            await Page.Locator("#txtMidterm").FillAsync("85");
            await Page.Locator("#txtFinal").FillAsync("90");
            await Page.Locator("#ddlRemarks").SelectOptionAsync("Passed");

            await Page.Locator("#btnSaveGrade").ClickAsync();

            await Expect(Page.Locator("#lblGradeMsg"))
                .ToContainTextAsync("Student grade saved.");

            TestContext.Out.WriteLine(
                "TC-022 passed: Student grades were saved successfully."
            );
        }


        [Order(23)]
        [Test]
        public async Task TC023_RejectBlankMidtermGrade()
        {
            string username = Environment.GetEnvironmentVariable("TEACHER_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("TEACHER_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            await Page.Locator("#ddlGradeClass").SelectOptionAsync("5");
            await Page.WaitForTimeoutAsync(1000);

            await Page.Locator("#ddlClassStudents").SelectOptionAsync("4");
            await Page.Locator("#txtMidterm").FillAsync("");
            await Page.Locator("#txtFinal").FillAsync("90");
            await Page.Locator("#ddlRemarks").SelectOptionAsync("Passed");

            await Page.Locator("#btnSaveGrade").ClickAsync();

            await Expect(Page.Locator("#lblGradeMsg"))
                .ToContainTextAsync("Enter valid numeric midterm and final grades.");

            TestContext.Out.WriteLine(
                "TC-023 passed: Blank midterm grade was rejected."
            );
        }


        [Order(24)]
        [Test]
        public async Task TC024_RejectBlankFinalGrade()
        {
            string username = Environment.GetEnvironmentVariable("TEACHER_USERNAME")!;
            string password = Environment.GetEnvironmentVariable("TEACHER_PASSWORD")!;

            await Page.GotoAsync("https://localhost:44333/Login");
            await Page.Locator("#txtUsername").FillAsync(username);
            await Page.Locator("#txtPassword").FillAsync(password);
            await Page.Locator("#btnLogin").ClickAsync();
            await Page.WaitForTimeoutAsync(2000);

            await Page.Locator("#ddlGradeClass").SelectOptionAsync("5");
            await Page.WaitForTimeoutAsync(1000);

            await Page.Locator("#ddlClassStudents").SelectOptionAsync("4");
            await Page.Locator("#txtMidterm").FillAsync("85");
            await Page.Locator("#txtFinal").FillAsync("");
            await Page.Locator("#ddlRemarks").SelectOptionAsync("Passed");

            await Page.Locator("#btnSaveGrade").ClickAsync();

            await Expect(Page.Locator("#lblGradeMsg"))
                .ToContainTextAsync("Enter valid numeric midterm and final grades.");

            TestContext.Out.WriteLine(
                "TC-024 passed: Blank final grade was rejected."
            );
        }

    
    [Order(25)]
    [Test]
    public async Task TC025_UpdateExistingGradeRecord()
    {
        string username = Environment.GetEnvironmentVariable("TEACHER_USERNAME")!;
        string password = Environment.GetEnvironmentVariable("TEACHER_PASSWORD")!;

        await Page.GotoAsync("https://localhost:44333/Login");
        await Page.Locator("#txtUsername").FillAsync(username);
        await Page.Locator("#txtPassword").FillAsync(password);
        await Page.Locator("#btnLogin").ClickAsync();
        await Page.WaitForTimeoutAsync(2000);

        await Page.Locator("#ddlGradeClass").SelectOptionAsync("5");
        await Page.WaitForTimeoutAsync(1000);

        await Page.Locator("#ddlClassStudents").SelectOptionAsync("4");
        await Page.Locator("#txtMidterm").FillAsync("88");
        await Page.Locator("#txtFinal").FillAsync("92");
        await Page.Locator("#ddlRemarks").SelectOptionAsync("Passed");

        await Page.Locator("#btnSaveGrade").ClickAsync();

        await Expect(Page.Locator("#lblGradeMsg"))
            .ToContainTextAsync("Student grade saved.");

        TestContext.Out.WriteLine(
            "TC-025 passed: Existing student grade record was updated."
        );
    }



    }

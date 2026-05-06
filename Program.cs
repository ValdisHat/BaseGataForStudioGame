using Gtk;
using GObject;
using MySqlConnector;
using System;
using System.Data;
using System.Threading.Tasks;
using static Gtk.Orientation;

namespace MariaDBGUI
{

    class Program
    {
        public const string connectionString = "Server=localhost;Database=game_db;User=root;Password=**********;";
        static async Task Main(string[] args)
        {
            

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();


            

            var app = Gtk.Application.New("org.example.gtkbuttons", Gio.ApplicationFlags.DefaultFlags);
            app.OnActivate += async (sender, _) =>
            {
                var window = ApplicationWindow.New(app);
                window.Title = "Studio Game";
                window.SetDefaultSize(250, 200);
                window.Resizable = false;
                //------Video_Game---------------
                var windowVideoGame = Window.New();
                windowVideoGame.Title = "Video Game";
                windowVideoGame.SetDefaultSize(900, 400);
                var storeVG = Gio.ListStore.New(Video_Game.GetGType());
                var modelVG = SingleSelection.New(storeVG);
                var columnViewVG = ColumnView.New(modelVG);

                // Колонки Video Game (включая ID и Release_Date)
                CreateColumn(columnViewVG, "ID", BindGameID);
                CreateColumn(columnViewVG, "Game Name", BindGameName);
                CreateColumn(columnViewVG, "Status", BindGameStatus);
                CreateColumn(columnViewVG, "Budget", BindBudget);
                CreateColumn(columnViewVG, "Release Date", BindReleaseDate);

                var (nameEntry, statusEntry, budgetEntry, dateEntry) = CreateFourEntries("Game Name", "Status", "Budget", "Release Date (YYYY-MM-DD)");

                await LoadVideoGames(storeVG);
                var addBtnVG = Button.NewWithLabel("Add Game");
                addBtnVG.OnClicked += async (s, e) => await AddVideoGame(nameEntry, statusEntry, budgetEntry, dateEntry, storeVG);
                
                var updBtnVG = Button.NewWithLabel("Update");
                updBtnVG.OnClicked += async (s, e) => await UpdateVideoGame(modelVG, nameEntry, statusEntry, budgetEntry, dateEntry, storeVG);

                var delBtnVG = Button.NewWithLabel("Delete");
                delBtnVG.OnClicked += async (s, e) => await DeleteColumn(modelVG, storeVG);

                var vgBox = Box.New(Vertical, 5);
                vgBox.Append(columnViewVG);
                vgBox.Append(nameEntry.Parent ?? nameEntry);
                vgBox.Append(addBtnVG);
                vgBox.Append(updBtnVG);
                vgBox.Append(delBtnVG);
                windowVideoGame.SetChild(vgBox);
                
                //------Video_Game---------------
                

                //------Milestone-----------------
                var windowMilestone = Window.New();
                windowMilestone.Title = "Milestone";
                windowMilestone.SetDefaultSize(800, 500);

                var storeMil = Gio.ListStore.New(Milestone.GetGType());
                var modelMil = SingleSelection.New(storeMil);
                var columnViewMil = ColumnView.New(modelMil);

                CreateColumn(columnViewMil, "ID",            BindMilestoneID);
                CreateColumn(columnViewMil, "Game ID",       BindMilestoneGameID);
                CreateColumn(columnViewMil, "Name",          BindMilestoneName);
                CreateColumn(columnViewMil, "Status",        BindMilestoneStatus);

                var (gameIdEntry, milNameEntry, milStatusEntry) = CreateThreeEntries(
                    "Game ID", "Milestone Name", "Milestone Status");

                await LoadMilestones(storeMil);
                var addBtnMil = Button.NewWithLabel("Add Milestone");
                addBtnMil.OnClicked += async (s, e) => await AddMilestone(gameIdEntry, milNameEntry, milStatusEntry, storeMil);

                var updBtnMil = Button.NewWithLabel("Update");
                updBtnMil.OnClicked += async (s, e) => await UpdateMilestone(modelMil, gameIdEntry, milNameEntry, milStatusEntry, storeMil);

                var delBtnMil = Button.NewWithLabel("Delete");
                delBtnMil.OnClicked += async (s, e) => await DeleteColumn(modelMil, storeMil);


                var milBox = Box.New(Vertical, 5);
                milBox.Append(columnViewMil);
                milBox.Append(gameIdEntry.Parent ?? gameIdEntry);
                milBox.Append(addBtnMil);
                milBox.Append(updBtnMil);
                milBox.Append(delBtnMil);
                windowMilestone.SetChild(milBox);
                //------Milestone-----

                // ----Publisher------
                var windowPublisher = Window.New();
                windowPublisher.Title = "Publisher";
                windowPublisher.SetDefaultSize(800, 500);

                var storePub = Gio.ListStore.New(Publisher.GetGType());
                var modelPub = SingleSelection.New(storePub);
                var columnViewPub = ColumnView.New(modelPub);

                CreateColumn(columnViewPub, "ID", BindPublisherID);
                CreateColumn(columnViewPub, "Name", BindPublisherName);


                var pubNameEntry = Entry.New(); pubNameEntry.PlaceholderText = "Publisher Name";
                var box = Box.New(Horizontal, 5);
                box.Append(pubNameEntry);

                var addBtnPub = Button.NewWithLabel("Add Publisher");
                await LoadPublisher(storePub);
                addBtnPub.OnClicked += async (s, e) => await AddPublisher(pubNameEntry, storePub);
                
                var updBtnPub = Button.NewWithLabel("Update");
                updBtnPub.OnClicked += async (s, e) => await UpdatePublisher(modelPub, pubNameEntry, storePub);

                var delBtnPub = Button.NewWithLabel("Delete");
                delBtnPub.OnClicked += async (s, e) => await DeleteColumn(modelPub, storePub);

                var pubBox = Box.New(Vertical, 5);
                pubBox.Append(columnViewPub);
                pubBox.Append(addBtnPub);
                pubBox.Append(updBtnPub);
                pubBox.Append(delBtnPub);
                pubBox.Append(pubNameEntry.Parent ?? pubNameEntry);
                windowPublisher.SetChild(pubBox);
                // ----Publisher------

                // ----Employee------
                var windowEmployee = Window.New();
                windowEmployee.Title = "Employee";
                windowEmployee.SetDefaultSize(800, 500);

                var storeEmp = Gio.ListStore.New(Employee.GetGType());
                var modelEmp = SingleSelection.New(storeEmp);
                var columnViewEmp = ColumnView.New(modelEmp);

                CreateColumn(columnViewEmp, "ID", BindEmployeeID);
                CreateColumn(columnViewEmp, "Full Name", BindEmployeeName);
                CreateColumn(columnViewEmp, "Role", BindEmployeeRole);

                var (empNameEntry, empRoleEntry) = CreateTwoEntries(
                    "Employee Name", "Employee Role");



                var addBtnEmp = Button.NewWithLabel("Add Employee");
                await LoadEmployee(storeEmp);
                addBtnEmp.OnClicked += async (s, e) => await AddEmployee(empNameEntry, empRoleEntry, storeEmp);

                var updBtnEmp = Button.NewWithLabel("Update");
                updBtnEmp.OnClicked += async (s, e) => await UpdateEmployee(modelEmp, empNameEntry, empRoleEntry, storeEmp);

                var delBtnEmp = Button.NewWithLabel("Delete");
                delBtnEmp.OnClicked += async (s, e) => await DeleteColumn(modelEmp, storeEmp);

                var empBox = Box.New(Vertical, 5);
                empBox.Append(columnViewEmp);
                empBox.Append(addBtnEmp);
                empBox.Append(updBtnEmp);
                empBox.Append(delBtnEmp);
                empBox.Append(empNameEntry.Parent ?? empNameEntry);
                windowEmployee.SetChild(empBox);
                // ----Employee------

                // ----Team_Assignment------
                var windowTeamAssignment = Window.New();
                windowTeamAssignment.Title = "Team Assignment";
                windowTeamAssignment.SetDefaultSize(800, 500);

                var storeTA = Gio.ListStore.New(Team_Assignment.GetGType());
                var modelTA = SingleSelection.New(storeTA);
                var columnViewTA = ColumnView.New(modelTA);

                CreateColumn(columnViewTA, "ID", BindTeamAssignmentID);
                CreateColumn(columnViewTA, "Game ID", BindTeamAssignmentGameID);
                CreateColumn(columnViewTA, "Employee ID", BindTeamAssignmentEmployeeID);
                CreateColumn(columnViewTA, "Role in Game", BindTeamAssignmentRoleInGame);

                var (taGameIdEntry, taEmployeeIdEntry, taRoleInGameEntry) = CreateThreeEntries(
                    "Game ID", "Employee ID", "Role in Game");



                var addBtnTA = Button.NewWithLabel("Add Employee");
                await LoadTeamAssignment(storeTA);
                addBtnTA.OnClicked += async (s, e) => await AddTeamAssignment(taGameIdEntry, taEmployeeIdEntry, taRoleInGameEntry, storeTA);

                var updBtnTA = Button.NewWithLabel("Update");
                updBtnTA.OnClicked += async (s, e) => await UpdateTeamAssignment(modelTA, taGameIdEntry, taEmployeeIdEntry, taRoleInGameEntry, storeTA);

                var delBtnTA = Button.NewWithLabel("Delete");
                delBtnTA.OnClicked += async (s, e) => await DeleteColumn(modelTA, storeTA);

                var taBox = Box.New(Vertical, 5);
                taBox.Append(columnViewTA);
                taBox.Append(addBtnTA);
                taBox.Append(updBtnTA);
                taBox.Append(delBtnTA);
                taBox.Append(taGameIdEntry.Parent ?? taGameIdEntry);
                windowTeamAssignment.SetChild(taBox);
                // ----Team_Assignment------

                // ----Contract------
                var windowContract = Window.New();
                windowContract.Title = "Contract";
                windowContract.SetDefaultSize(800, 500);

                var storeContr = Gio.ListStore.New(Contract.GetGType());
                var modelContr = SingleSelection.New(storeContr);
                var columnViewContr = ColumnView.New(modelContr);

                CreateColumn(columnViewContr, "ID", BindContractID);
                CreateColumn(columnViewContr, "Game ID", BindContractGameID);
                CreateColumn(columnViewContr, "Publisher ID", BindContractPublisherID);
                CreateColumn(columnViewContr, "Contract Type", BindContractType);
                CreateColumn(columnViewContr, "Amount", BindContractAmount);

                var (contrGameIdEntry, contrPublisherIdEntry, contractTypeEntry, amountEntry ) = CreateFourEntries(
                    "Game ID", "Publisher ID", "Contract Type", "Amount");



                var addBtnContr = Button.NewWithLabel("Add Contract");
                await LoadContract(storeContr);
                addBtnContr.OnClicked += async (s, e) => await AddContract(contrGameIdEntry, contrPublisherIdEntry, contractTypeEntry, amountEntry, storeContr);
                
                var updBtnContr = Button.NewWithLabel("Update");
                updBtnContr.OnClicked += async (s, e) => await UpdateContract(modelContr, contrGameIdEntry, contrPublisherIdEntry, contractTypeEntry, amountEntry, storeContr);

                var delBtnContr = Button.NewWithLabel("Delete");
                delBtnContr.OnClicked += async (s, e) => await DeleteColumn(modelContr, storeContr);

                var contrBox = Box.New(Vertical, 5);
                contrBox.Append(columnViewContr);
                contrBox.Append(addBtnContr);
                contrBox.Append(updBtnContr);
                contrBox.Append(delBtnContr);
                contrBox.Append(contrGameIdEntry.Parent ?? contrGameIdEntry);
                windowContract.SetChild(contrBox);
                // ----Contract------
                



                var vbox = Box.New(Orientation.Vertical, 30);
                vbox.Halign = Align.Center;

                // Кнопка 1
                var button1 = new Button()
                {
                    Label = "Видео Игра"

                };
                button1.OnClicked += (sender, e) =>
                {
                    windowVideoGame.Show();
                };


                // Кнопка 2
                var button2 = new Button()
                {
                    Label = "Веха"
                };
                button2.OnClicked += (sender, e) =>
                {
                    windowMilestone.Show();

                };

                // Кнопка 3
                var button3 = new Button()
                {
                    Label = "Сотрудник"
                };
                button3.OnClicked += (sender, e) =>
                {
                    windowEmployee.Show();
                };


                // Кнопка 4
                var button4 = new Button()
                {
                    Label = "Издатель"
                };
                button4.OnClicked += (sender, e) =>
                {
                    windowPublisher.Show();
                };

                // Кнопка 5
                var button5 = new Button()
                {
                    Label = "Назначение команды"
                };
                button5.OnClicked += (sender, e) =>
                {
                    windowTeamAssignment.Show();
                };

                var button6 = new Button()
                {
                    Label = "Контракт"
                };
                button6.OnClicked += (sender, e) =>
                {
                    windowContract.Show();
                };


                vbox.Append(button1);
                vbox.Append(button2);
                vbox.Append(button3);
                vbox.Append(button4);
                vbox.Append(button5);
                vbox.Append(button6);

                window.SetChild(vbox);
                window.Show();
            };

            app.RunWithSynchronizationContext(null);



            // ----Game------
            void BindGameName(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                // получаем Label
                Label? label = (Label?)listitem.GetChild();
                // получаем данные из модели
                if (listitem.Item == null || label == null) return;
                // установка значений виджетов
                Video_Game video_game = (Video_Game)listitem.Item;
                label.Label_ = video_game.Game_Name;
            }

            void BindGameStatus(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                // получаем Label
                Label? label = (Label?)listitem.GetChild();
                // получаем данные из модели
                if (listitem.Item == null || label == null) return;

                // установка значений виджетов
                Video_Game video_game = (Video_Game)listitem.Item;
                label.Label_ = video_game.Game_Status;
            }

            void BindBudget(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                // получаем Label
                Label? label = (Label?)listitem.GetChild();
                // получаем данные из модели
                if (listitem.Item == null || label == null) return;

                // установка значений виджетов
                Video_Game video_game = (Video_Game)listitem.Item;
                label.Label_ = video_game.Budget.ToString();
            }

            static void BindGameID(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                // получаем Label
                Label? label = (Label?)listitem.GetChild();
                // получаем данные из модели
                if (listitem.Item == null || label == null) return;

                // установка значений виджетов
                Video_Game video_game = (Video_Game)listitem.Item;
                label.Label_ = video_game.ID.ToString();
            }

            static void BindReleaseDate(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                // получаем Label
                Label? label = (Label?)listitem.GetChild();
                // получаем данные из модели
                if (listitem.Item == null || label == null) return;
                // установка значений виджетов
                Video_Game video_game = (Video_Game)listitem.Item;
                label.Label_ = video_game.Release_Date;
            }

            static async Task LoadVideoGames(Gio.ListStore store)
            {
                store.RemoveAll();
                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();
                var dt = await DatabaseHelper.GetGames(conn);
                foreach (DataRow r in dt.Rows)
                {
                    var vg = new Video_Game(
                        (int)r["ID"],
                        r["Game_Name"]?.ToString() ?? "",
                        r["Game_Status"]?.ToString() ?? "",
                        Convert.ToDouble(r["Budget"]),
                        r["Release_Date"]?.ToString() ?? ""
                    );
                    store.Append(vg);
                }
            }

            static async Task AddVideoGame(Entry name, Entry status, Entry budget, Entry date, Gio.ListStore store)
            {
                if (string.IsNullOrWhiteSpace(name.GetText()) || string.IsNullOrWhiteSpace(budget.GetText())) return;
                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();
                await DatabaseHelper.InsertGame(conn, name.GetText(), status.GetText(), double.Parse(budget.GetText()), date.GetText());
                await LoadVideoGames(store);

            }
            
            static async Task UpdateVideoGame(SingleSelection sel, Entry n, Entry s, Entry b, Entry d, Gio.ListStore store)
            {
                var obj = sel.SelectedItem;
                if (obj is not Video_Game vg) return;

                using var c = new MySqlConnection(connectionString);
                await c.OpenAsync();
                await DatabaseHelper.Update(c, "Video_Game", vg.ID!.Value, "Game_Name", n.GetText());
                await DatabaseHelper.Update(c, "Video_Game", vg.ID!.Value, "Game_Status", s.GetText());
                await DatabaseHelper.Update(c, "Video_Game", vg.ID!.Value, "Budget", double.Parse(b.GetText()));
                await DatabaseHelper.Update(c, "Video_Game", vg.ID!.Value, "Release_Date", d.GetText());
                await LoadVideoGames(store);
            }
            // ----Game------

            // ----Milestone------
            static void BindMilestoneID(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Milestone milestone = (Milestone)listitem.Item;
                label.Label_ = milestone.ID.ToString();
            }

            static void BindMilestoneGameID(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Milestone milestone = (Milestone)listitem.Item;
                label.Label_ = milestone.Game_ID.ToString();
            }

            static void BindMilestoneName(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Milestone milestone = (Milestone)listitem.Item;
                label.Label_ = milestone.Milestone_Name;
            }

            static void BindMilestoneStatus(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Milestone milestone = (Milestone)listitem.Item;
                label.Label_ = milestone.Milestone_Status;
            }
            
            static async Task LoadMilestones(Gio.ListStore store)
            {
                store.RemoveAll();
                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();
                var dt = await DatabaseHelper.GetMilestones(conn);
                foreach (DataRow r in dt.Rows)
                {
                    var m = new Milestone(
                        (int)r["ID"],
                        (int)r["Game_ID"],
                        r["Milestone_Name"]?.ToString() ?? "",
                        r["Milestone_Status"]?.ToString() ?? ""
                    );
                    store.Append(m);
                }
            }

            static async Task AddMilestone(Entry gameIdEntry, Entry nameEntry, Entry statusEntry, Gio.ListStore store)
            {
                if (string.IsNullOrWhiteSpace(nameEntry.GetText())) return;

                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();

                await DatabaseHelper.InsertMilestone(
                    conn,
                    int.TryParse(gameIdEntry.GetText(), out var gid) ? gid : 0,
                    nameEntry.GetText(),
                    statusEntry.GetText()
                );

                await LoadMilestones(store);

                gameIdEntry.SetText(""); nameEntry.SetText(""); statusEntry.SetText("");
            }
            
            static async Task UpdateMilestone(SingleSelection sel, Entry gid, Entry n, Entry s, Gio.ListStore store)
            {
                var obj = sel.SelectedItem;
                if (obj is not Milestone m) return;


                using var c = new MySqlConnection(connectionString);
                await c.OpenAsync();
                await DatabaseHelper.Update(c, "Milestone", m.ID!.Value, "Game_ID", int.Parse(gid.GetText()));
                await DatabaseHelper.Update(c, "Milestone", m.ID!.Value, "Milestone_Name", n.GetText());
                await DatabaseHelper.Update(c, "Milestone", m.ID!.Value, "Milestone_Status", s.GetText());
                await LoadMilestones(store);
            }
                
            // ----Milestone------

            // ----Publisher------
            static void BindPublisherID(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Publisher publisher = (Publisher)listitem.Item;
                label.Label_ = publisher.ID.ToString();
            }
            
            static void BindPublisherName(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Publisher publisher = (Publisher)listitem.Item;
                label.Label_ = publisher.Publisher_Name;
            }

            static async Task LoadPublisher(Gio.ListStore store)
            {
                store.RemoveAll();
                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();
                var dt = await DatabaseHelper.GetPublisher(conn);
                foreach (DataRow r in dt.Rows)
                {
                    var p = new Publisher(
                        (int)r["ID"],
                        r["Publisher_Name"]?.ToString() ?? ""
                    );
                    store.Append(p);
                }
            }

            static async Task AddPublisher(Entry nameEntry, Gio.ListStore store)
            {
                if (string.IsNullOrWhiteSpace(nameEntry.GetText())) return;

                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();

                await DatabaseHelper.InsertPublisher(
                    conn,
                    nameEntry.GetText()
                );

                await LoadPublisher(store);

                nameEntry.SetText("");
            }

            static async Task UpdatePublisher(SingleSelection sel, Entry nameEntry, Gio.ListStore store)
            {
                var obj = sel.SelectedItem;
                if (obj is not Publisher p) return;

                using var c = new MySqlConnection(connectionString);
                await c.OpenAsync();
                await DatabaseHelper.Update(c, "Publisher", p.ID!.Value, "Publisher_Name", nameEntry.GetText());
                await LoadPublisher(store);
            }
            // ----Publishe------

            // ----Employee------
            static void BindEmployeeID(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Employee employee = (Employee)listitem.Item;
                label.Label_ = employee.ID.ToString();
            }

            static void BindEmployeeName(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Employee employee = (Employee)listitem.Item;
                label.Label_ = employee.Full_Name;
            }

            static void BindEmployeeRole(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Employee employee = (Employee)listitem.Item;
                label.Label_ = employee.Employee_Role;
            }
            
            static async Task LoadEmployee(Gio.ListStore store)
            {
                store.RemoveAll();
                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();
                var dt = await DatabaseHelper.GetEmployee(conn);
                foreach (DataRow r in dt.Rows)
                {
                    var e = new Employee(
                        (int)r["ID"],
                        r["Full_Name"]?.ToString() ?? "",
                        r["Employee_Role"]?.ToString() ?? ""
                    );
                    store.Append(e);
                }
            }
            
            static async Task AddEmployee(Entry nameEntry,Entry roleEntry, Gio.ListStore store)
            {
                if (string.IsNullOrWhiteSpace(roleEntry.GetText()) || string.IsNullOrWhiteSpace(nameEntry.GetText())) return;

                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();

                await DatabaseHelper.InsertEmployee(
                    conn,
                    nameEntry.GetText(),
                    roleEntry.GetText()
                );

                await LoadEmployee(store);

                nameEntry.SetText(""); roleEntry.SetText("");
            }
            
            static async Task UpdateEmployee(SingleSelection sel, Entry nameEntry, Entry roleEntry, Gio.ListStore store)
            {
                var obj = sel.SelectedItem;
                if (obj is not Employee e) return;

                using var c = new MySqlConnection(connectionString);
                await c.OpenAsync();
                await DatabaseHelper.Update(c, "Employee", e.ID!.Value, "Full_Name", nameEntry.GetText());
                await DatabaseHelper.Update(c, "Employee", e.ID!.Value, "Employee_Role", roleEntry.GetText());
                await LoadEmployee(store);
            }
            // ----Employee------

            // ----Team_Assignment------
            static void BindTeamAssignmentID(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Team_Assignment team_assignment = (Team_Assignment)listitem.Item;
                label.Label_ = team_assignment.ID.ToString();
            }

            static void BindTeamAssignmentGameID(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Team_Assignment team_assignment = (Team_Assignment)listitem.Item;
                label.Label_ = team_assignment.Game_ID.ToString();
            }

            static void BindTeamAssignmentEmployeeID(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Team_Assignment team_assignment = (Team_Assignment)listitem.Item;
                label.Label_ = team_assignment.Employee_ID.ToString();
            }

            static void BindTeamAssignmentRoleInGame(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Team_Assignment team_assignment = (Team_Assignment)listitem.Item;
                label.Label_ = team_assignment.Role_in_Game;
            }
            
            static async Task LoadTeamAssignment(Gio.ListStore store)
            {
                store.RemoveAll();
                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();
                var dt = await DatabaseHelper.GetTeam_Assignment(conn);
                foreach (DataRow r in dt.Rows)
                {
                    var ta = new Team_Assignment(
                        (int)r["ID"],
                        (int)r["Game_ID"],
                        (int)r["Employee_ID"],
                        r["Role_in_Game"]?.ToString() ?? ""

                    );
                    store.Append(ta);
                }
            }
            
            static async Task AddTeamAssignment(Entry gameIdEntry,Entry employeeIdEntry, Entry roleInGameEntry, Gio.ListStore store)
            {
                if (string.IsNullOrWhiteSpace(gameIdEntry.GetText()) || string.IsNullOrWhiteSpace(employeeIdEntry.GetText())) return;

                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();

                await DatabaseHelper.InsertTeamAssignment(
                    conn,
                    int.TryParse(gameIdEntry.GetText(), out var gid) ? gid : 0,
                    int.TryParse(employeeIdEntry.GetText(), out var eid) ? eid : 0,
                    roleInGameEntry.GetText()
                );

                await LoadTeamAssignment(store);

                gameIdEntry.SetText(""); employeeIdEntry.SetText(""); roleInGameEntry.SetText("");
            }
            
            static async Task UpdateTeamAssignment(SingleSelection sel, Entry gameIdEntry,Entry employeeIdEntry, Entry roleInGameEntry, Gio.ListStore store)
            {
                var obj = sel.SelectedItem;
                if (obj is not Team_Assignment ta) return;

                using var c = new MySqlConnection(connectionString);
                await c.OpenAsync();
                await DatabaseHelper.Update(c, "Team_Assignment", ta.ID!.Value, "Game_ID", int.Parse(gameIdEntry.GetText()));
                await DatabaseHelper.Update(c, "Team_Assignment", ta.ID!.Value, "Employee_ID", int.Parse(employeeIdEntry.GetText()));
                await DatabaseHelper.Update(c, "Team_Assignment", ta.ID!.Value, "Role_In_Game", roleInGameEntry.GetText());
                await LoadTeamAssignment(store);
            }
            // ----Team_Assignment------

            // ----Contract------
            static void BindContractID(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Contract contract = (Contract)listitem.Item;
                label.Label_ = contract.ID.ToString();
            }

            static void BindContractGameID(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Contract contract = (Contract)listitem.Item;
                label.Label_ = contract.Game_ID.ToString();
            }

            static void BindContractPublisherID(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Contract contract = (Contract)listitem.Item;
                label.Label_ = contract.Publisher_ID.ToString();
            }

            static void BindContractType(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Contract contract = (Contract)listitem.Item;
                label.Label_ = contract.Contract_Type;
            }

            static void BindContractAmount(SignalListItemFactory.BindSignalArgs e)
            {
                ListItem listitem = (ListItem)e.Object;
                Label? label = (Label?)listitem.GetChild();
                if (listitem.Item == null || label == null) return;
                Contract contract = (Contract)listitem.Item;
                label.Label_ = contract.Amount.ToString();
            }

            static async Task LoadContract(Gio.ListStore store)
            {
                store.RemoveAll();
                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();
                var dt = await DatabaseHelper.GetContract(conn);
                foreach (DataRow r in dt.Rows)
                {
                    var c = new Contract(
                        (int)r["ID"],
                        (int)r["Game_ID"],
                        (int)r["Publisher_ID"],
                        r["Contract_Type"]?.ToString() ?? "",
                        Convert.ToDouble(r["Amount"])

                    );
                    store.Append(c);
                }
            }

            static async Task AddContract(Entry gameIdEntry,Entry publisherIdEntry, Entry contractTypeEntry, Entry amountEntry, Gio.ListStore store)
            {
                if (string.IsNullOrWhiteSpace(gameIdEntry.GetText()) || string.IsNullOrWhiteSpace(publisherIdEntry.GetText())) return;

                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();

                await DatabaseHelper.InsertContract(
                    conn,
                    int.TryParse(gameIdEntry.GetText(), out var gid) ? gid : 0,
                    int.TryParse(publisherIdEntry.GetText(), out var pid) ? pid : 0,
                    contractTypeEntry.GetText(),
                    double.TryParse(amountEntry.GetText(), out var a) ? a : 0
                );

                await LoadContract(store);

                gameIdEntry.SetText(""); publisherIdEntry.SetText(""); contractTypeEntry.SetText(""); amountEntry.SetText("");
            }

            static async Task UpdateContract(SingleSelection sel, Entry gameIdEntry,Entry publisherIdEntry, Entry contractTypeEntry, Entry amountEntry, Gio.ListStore store)
            {
                var obj = sel.SelectedItem;
                if (obj is not Contract cont) return;

                using var c = new MySqlConnection(connectionString);
                await c.OpenAsync();
                await DatabaseHelper.Update(c, "Contract", cont.ID!.Value, "Game_ID", int.Parse(gameIdEntry.GetText()));
                await DatabaseHelper.Update(c, "Contract", cont.ID!.Value, "Publisher_ID", int.Parse(publisherIdEntry.GetText()));
                await DatabaseHelper.Update(c, "Contract", cont.ID!.Value, "Contract_Type", contractTypeEntry.GetText());
                await DatabaseHelper.Update(c, "Contract", cont.ID!.Value, "Amount", double.Parse(amountEntry.GetText()));
                await LoadContract(store);
            }
            // ----Contract------



            static void CreateColumn(ColumnView view, string title, Action<SignalListItemFactory.BindSignalArgs> bind)
            {
                var factory = SignalListItemFactory.New();
                factory.OnSetup += (f, e) => { var item = (ListItem)e.Object; item.SetChild(Label.New("")); };
                factory.OnBind += (f, e) => bind(e);
                view.AppendColumn(ColumnViewColumn.New(title, factory));
            }

            static (Entry, Entry, Entry, Entry) CreateFourEntries(params string[] placeholders)
            {
                var box = Box.New(Horizontal, 5);
                var e1 = Entry.New(); e1.PlaceholderText = placeholders[0];
                var e2 = Entry.New(); e2.PlaceholderText = placeholders[1];
                var e3 = Entry.New(); e3.PlaceholderText = placeholders[2];
                var e4 = Entry.New(); e4.PlaceholderText = placeholders[3];
                box.Append(e1); box.Append(e2); box.Append(e3); box.Append(e4);
                // Возвращаем как кортеж — никаких out-параметров!
                return (e1, e2, e3, e4);
            }

            static (Entry, Entry, Entry) CreateThreeEntries(params string[] placeholders)
            {
                var box = Box.New(Horizontal, 5);
                var e1 = Entry.New(); e1.PlaceholderText = placeholders[0];
                var e2 = Entry.New(); e2.PlaceholderText = placeholders[1];
                var e3 = Entry.New(); e3.PlaceholderText = placeholders[2];
                box.Append(e1); box.Append(e2); box.Append(e3);
                return (e1, e2, e3);
            }

            static (Entry, Entry) CreateTwoEntries(params string[] placeholders)
            {
                var box = Box.New(Horizontal, 5);
                var e1 = Entry.New(); e1.PlaceholderText = placeholders[0];
                var e2 = Entry.New(); e2.PlaceholderText = placeholders[1];
                box.Append(e1); box.Append(e2);
                return (e1, e2);
            }
        
            static async Task DeleteColumn(SingleSelection sel, Gio.ListStore store)
            {
                var obj = sel.SelectedItem;
                using var c = new MySqlConnection(connectionString);
                await c.OpenAsync();
                if (obj is Video_Game vg)
                {
                    await DatabaseHelper.Delete(c, "Video_Game", vg.ID!.Value);
                    await LoadVideoGames(store);
                }
                else if (obj is Milestone m)
                {
                    await DatabaseHelper.Delete(c, "Milestone", m.ID!.Value);
                    await LoadMilestones(store);
                }
                else if (obj is Publisher p)
                {
                    await DatabaseHelper.Delete(c, "Publisher", p.ID!.Value);
                    await LoadPublisher(store);
                }
                else if (obj is Employee e)
                {
                    await DatabaseHelper.Delete(c, "Employee", e.ID!.Value);
                    await LoadEmployee(store);
                }
                else if (obj is Team_Assignment ta)
                {
                    await DatabaseHelper.Delete(c, "Team_Assignment", ta.ID!.Value);
                    await LoadTeamAssignment(store);
                }
                else if (obj is Contract contr)
                {
                    await DatabaseHelper.Delete(c, "Contract", contr.ID!.Value);
                    await LoadContract(store);
                }
                else { return; }

                
                

            }
        }

    }
    

    static class DatabaseHelper
    {
        public static async Task<DataTable> GetGames(MySqlConnection c)
        {
            var dt = new DataTable();
            new MySqlDataAdapter("SELECT ID, Game_Name, Game_Status, Budget, Release_Date FROM Video_Game", c).Fill(dt);
            return dt;
        }
        public static async Task<DataTable> GetMilestones(MySqlConnection c)
        {
            var dt = new DataTable();
            new MySqlDataAdapter("SELECT ID, Game_ID, Milestone_Name, Milestone_Status FROM Milestone", c).Fill(dt);
            return dt;
        }
        public static async Task<DataTable> GetPublisher(MySqlConnection c)
        {
            var dt = new DataTable();
            new MySqlDataAdapter("SELECT ID, Publisher_Name FROM Publisher", c).Fill(dt);
            return dt;
        }
        public static async Task<DataTable> GetEmployee(MySqlConnection c)
        {
            var dt = new DataTable();
            new MySqlDataAdapter("SELECT ID, Full_Name, Employee_Role FROM Employee", c).Fill(dt);
            return dt;
        }
        public static async Task<DataTable> GetTeam_Assignment(MySqlConnection c)
        {
            var dt = new DataTable();
            new MySqlDataAdapter("SELECT ID, Game_ID, Employee_ID, Role_in_Game FROM Team_Assignment", c).Fill(dt);
            return dt;
        }
        public static async Task<DataTable> GetContract(MySqlConnection c)
        {
            var dt = new DataTable();
            new MySqlDataAdapter("SELECT ID, Game_ID, Publisher_ID, Contract_Type, Amount FROM Contract", c).Fill(dt);
            return dt;
        }
        public static async Task InsertGame(MySqlConnection connection, string Game_Name, string Game_Status, double Budget, string Release_Date)
        {
            var cmd = new MySqlCommand(
                "INSERT INTO Video_Game (Game_Name, Game_Status, Budget, Release_Date) VALUES (@Game_Name, @Game_Status, @Budget, @Release_Date)", connection);
            cmd.Parameters.AddWithValue("@Game_Name", Game_Name);
            cmd.Parameters.AddWithValue("@Game_Status", Game_Status);
            cmd.Parameters.AddWithValue("@Budget", Budget);
            cmd.Parameters.AddWithValue("@Release_Date", Release_Date);
            await cmd.ExecuteNonQueryAsync();
        }
        public static async Task InsertEmployee(MySqlConnection connection, string Full_Name, string Employee_Role)
        {
            var cmd = new MySqlCommand(
                "INSERT INTO Employee (Full_Name, Employee_Role) VALUES (@Full_Name, @Employee_Role)", connection);
            cmd.Parameters.AddWithValue("@Full_Name", Full_Name);
            cmd.Parameters.AddWithValue("@Employee_Role", Employee_Role);
            await cmd.ExecuteNonQueryAsync();
        }
        public static async Task InsertTeamAssignment(MySqlConnection connection, int Game_ID, int Employee_ID, string Role_in_Game)
        {
            var cmd = new MySqlCommand(
                "INSERT INTO Team_Assignment (Game_ID, Employee_ID, Role_in_Game) VALUES (@Game_ID, @Employee_ID, @Role_in_Game)", connection);
            cmd.Parameters.AddWithValue("@Game_ID", Game_ID);
            cmd.Parameters.AddWithValue("@Employee_ID", Employee_ID);
            cmd.Parameters.AddWithValue("@Role_in_Game", Role_in_Game);
            await cmd.ExecuteNonQueryAsync();
        }
        public static async Task InsertMilestone(MySqlConnection connection, int Game_ID, string Milestone_Name, string Milestone_Status)
        {
            var cmd = new MySqlCommand(
                "INSERT INTO Milestone (Game_ID, Milestone_Name, Milestone_Status) VALUES (@Game_ID, @Milestone_Name, @Milestone_Status)", connection);
            cmd.Parameters.AddWithValue("@Game_ID", Game_ID);
            cmd.Parameters.AddWithValue("@Milestone_Name", Milestone_Name);
            cmd.Parameters.AddWithValue("@Milestone_Status", Milestone_Status);
            await cmd.ExecuteNonQueryAsync();
        }
        public static async Task InsertPublisher(MySqlConnection connection, string Publisher_Name)
        {
            var cmd = new MySqlCommand(
                "INSERT INTO Publisher (Publisher_Name) VALUES (@Publisher_Name)", connection);
            cmd.Parameters.AddWithValue("@Publisher_Name", Publisher_Name);
            await cmd.ExecuteNonQueryAsync();
        }
        public static async Task InsertContract(MySqlConnection connection, int Game_ID, int Publisher_ID, string Contract_Type, double Amount)
        {
            var cmd = new MySqlCommand(
                "INSERT INTO Contract (Game_ID, Publisher_ID, Contract_Type, Amount) VALUES (@Game_ID, @Publisher_ID, @Contract_Type, @Amount)", connection);
            cmd.Parameters.AddWithValue("@Game_ID", Game_ID);
            cmd.Parameters.AddWithValue("@Publisher_ID", Publisher_ID);
            cmd.Parameters.AddWithValue("@Contract_Type", Contract_Type);
            cmd.Parameters.AddWithValue("@Amount", Amount);
            await cmd.ExecuteNonQueryAsync();
        }

        public static async Task Update(MySqlConnection connection, string Name_Tabl, int ID, string NameCol, object dataUpdating)
        {
            string sql = $"UPDATE {Name_Tabl} SET {NameCol} = @{NameCol} WHERE ID = @ID";
            using var cmd = new MySqlCommand(sql, connection);

            cmd.Parameters.AddWithValue($"@{NameCol}", dataUpdating);

            cmd.Parameters.AddWithValue("@ID", ID);

            await cmd.ExecuteNonQueryAsync();
        }

        public static async Task Delete(MySqlConnection connection, string Name_Tabl, int ID)
        {
            string sql = $"DELETE FROM {Name_Tabl} WHERE ID = @ID";
            var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@ID", ID);
            await cmd.ExecuteNonQueryAsync();
        }
    }

}
[Subclass<GObject.Object>]
public partial class Video_Game
{
    public int? ID { get; set; }
    public string? Game_Name { get; set; }
    public string? Game_Status { get; set; }
    public double? Budget { get; set; }
    public string? Release_Date { get; set; }

    public Video_Game(int id, string game_name, string game_status, double budget, string release_date) : this()
    {
        ID = id;
        Game_Name = game_name;
        Game_Status = game_status;
        Budget = budget;
        Release_Date = release_date;
    }
}

[Subclass<GObject.Object>]
public partial class Milestone
{
    public int? ID { get; set; }
    public int? Game_ID { get; set; }
    public string? Milestone_Name { get; set; }
    public string? Milestone_Status { get; set; }
    public Milestone(int id, int gid, string n, string s) : this()
    {
        ID = id;    
        Game_ID = gid;
        Milestone_Name = n;
        Milestone_Status = s;
    }
}

[Subclass<GObject.Object>]
public partial class Publisher
{

    public int? ID { get; set; }

    public string? Publisher_Name { get; set; }

    public Publisher(int id, string n) : this()
    {
        ID = id;
        Publisher_Name = n;
    }
}

[Subclass<GObject.Object>]
public partial class Employee
{
    public int? ID { get; set; }

    public string? Full_Name { get; set; }

    public string? Employee_Role { get; set; }
    public Employee(int id, string n, string er) : this()
    {
        ID = id;
        Full_Name = n;
        Employee_Role = er;
    }
}

[Subclass<GObject.Object>]
public partial class Team_Assignment
{
    public int? ID { get; set; }
    public int? Game_ID { get; set; }
    public int? Employee_ID { get; set; }
    public string? Role_in_Game { get; set; }
    public Team_Assignment(int id, int gid, int eid, string rig ) : this()
    {
        ID = id;
        Game_ID = gid;
        Employee_ID = eid;
        Role_in_Game = rig;

    }
}


[Subclass<GObject.Object>]
public partial class Contract
{
    public int? ID { get; set; }
    public int? Game_ID { get; set; }
    public int? Publisher_ID { get; set; }
    public string? Contract_Type { get; set; }
    public double? Amount { get; set; }
    public Contract(int id, int gid, int pid, string ct, double a ) : this()
    {
        ID = id;
        Game_ID = gid;
        Publisher_ID = pid;
        Contract_Type = ct;
        Amount = a;

    }
}

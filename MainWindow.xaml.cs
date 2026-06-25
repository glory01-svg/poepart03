using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace poepart03
{


    public partial class MainWindow : Window
    {//start of class


        //creating an instance for the class Array
        public ArrayList reply = new ArrayList();
        public ArrayList ignore = new ArrayList();
        user_name check_name = new user_name();

        // variables
        string username = string.Empty;
        string pre_question = string.Empty;
        int counting = 0;


        //creating a class training with an object name train_ai
        training train_ai = new training();


        //for the tasks class with database to add task for reminder
        //create an instance for the class tasks
        //with an object name manage_tasks
        tasks manage_tasks = new tasks();
        //global variable to hold the task details
        string task_name, task_description, task_dueDate, task_status = string.Empty;






        // Counter for tracking how many times the user has interacted (used for reminders)
        int count_interest = 0;

        // Tracks the current quiz question index
        int currentQuestionIndex = 0;

        // Holds the user’s current quiz score
        int score = 0;

        // Stores the user’s currently selected answer
        string selectedAnswer = null;

        // Stores the list of answer buttons for the current quiz question
        List<Button> answerButtons;

        // Holds the entire list of quiz questions
        List<Question_in_quiz> questions;

        // Handles loading quiz questions from storage or file
        Quiz_Question_Load load_Quiz = new Quiz_Question_Load();



        public MainWindow()
        {
            InitializeComponent();


            //store answers 
            new respond(reply, ignore) { };

            //train NLP on the run
            train_ai.Train();
            manage_tasks.CreateTableIfNotExists();
            //creating an instance for the class voice_greeting 
            //with an object name greet
            voice_greeting greet = new voice_greeting();

            //call the voice method
            greet.greet();

            // Dynamically add all buttons to the UI (custom logic)
            addAllButtons();

            // Load quiz questions automatically into the 'questions' list
            load_Quiz.autoLoadQuiz(ref questions);

            // Load questions into the UI for display or interaction
            loadQuestions();

        }







        // Switch to the Chats page
        private void chatting(object sender, RoutedEventArgs e)
        {
            // Show chats page and hide all others
            chat_page.Visibility = Visibility.Visible;
            HistoryPage.Visibility = Visibility.Hidden;
            reminderPage.Visibility = Visibility.Hidden;
            LogPage.Visibility = Visibility.Hidden;
            gamePage.Visibility = Visibility.Hidden;
        }

        // Switch to the Reminders page
        private void reminders(object sender, RoutedEventArgs e)
        {
            // Show reminders page and hide all others
            chat_page.Visibility = Visibility.Hidden;
            HistoryPage.Visibility = Visibility.Collapsed;
            reminderPage.Visibility = Visibility.Visible;
            LogPage.Visibility = Visibility.Hidden;
            gamePage.Visibility = Visibility.Hidden;



            //call the auto load task method, to show all the tasks
            autoLoad_task();
        }

        private void autoLoad_task()
        {
            throw new NotImplementedException();
        }

        // Switch to the History page
        private void history(object sender, RoutedEventArgs e)
        {
            // Show history page and hide all others
            chat_page.Visibility = Visibility.Hidden;
            HistoryPage.Visibility = Visibility.Visible;
            reminderPage.Visibility = Visibility.Hidden;
            LogPage.Visibility = Visibility.Hidden;
            gamePage.Visibility = Visibility.Hidden;


        }

        // Switch to the Activity Log page
        private void activity(object sender, RoutedEventArgs e)
        {
            // Show log page and hide all others
            chat_page.Visibility = Visibility.Hidden;
            HistoryPage.Visibility = Visibility.Hidden;
            reminderPage.Visibility = Visibility.Hidden;
            LogPage.Visibility = Visibility.Visible;
            gamePage.Visibility = Visibility.Hidden;

            // Scroll to the latest activity log entry

        }

        // Switch to the Game page
        private void game(object sender, RoutedEventArgs e)
        {
            // Show game page and hide all others
            chat_page.Visibility = Visibility.Hidden;
            HistoryPage.Visibility = Visibility.Hidden;
            reminderPage.Visibility = Visibility.Hidden;
            LogPage.Visibility = Visibility.Hidden;
            gamePage.Visibility = Visibility.Visible;
        }

        // Exit the application
        private void exit(object sender, RoutedEventArgs e)
        {
            // Terminate the application immediately
            System.Environment.Exit(0);
        }






        //method to add all the buttons
        private void addAllButtons()
        {

            answerButtons = new List<Button> {
        optionButtonOne,
        optionButtonTwo,
        optionButtonThree,
        optionButtonFour

        };

        }//end of code

        //reset buttons background 
        private void buttonReset()
        {
            //reseting the background color of the button when clicked
            foreach (Button clickButton in answerButtons)
            {
                //resetting the background color of the button
                clickButton.ClearValue(Button.BackgroundProperty);
                clickButton.Background = System.Windows.Media.Brushes.Gray;


            }


        }

        //creating a method to load the questions
        private void loadQuestions()
        {
            //checking if the user didnt complete the quiz
            if (currentQuestionIndex >= questions.Count)
            {
                //display message for when the quiz is not completed
                MessageBox.Show("Great job! You’ve completed the quiz with a score of " + score + ".\nThe game will now reset. Press OK to continue.");
                currentQuestionIndex = 0;
                score = 0;
                selectedAnswer = null;
                loadQuestions();
                return;
            }

            //get the question
            var foundQuestion = questions[currentQuestionIndex];
            question_asked.Text = foundQuestion.Text;

            //setting  up the score
            score_count.Text = "score.." + "\n" + score;

            //resetting the selected answer
            selectedAnswer = null;

            //resetting the buttons
            buttonReset();

            //randomizing answers
            List<string> allAnswers = new List<string>(foundQuestion.wrongAnswer);
            allAnswers.Add(foundQuestion.correctAnswer);

            //creating an instance for the randomize class
            Random getIndex = new Random();
            for (int count = 0; count < allAnswers.Count; count++)
            {
                int found_index = getIndex.Next(count, allAnswers.Count);

                (allAnswers[count], allAnswers[found_index]) = (allAnswers[found_index], allAnswers[count]);


            }

            //assigning answers to the buttons
            for (int count = 0; count < answerButtons.Count; count++)
            {
                answerButtons[count].Content = allAnswers[count];

            }



        }//end of code



        //quiz game code

        private void optionSelected(object sender, RoutedEventArgs e)
        {
            //calling the button reset method
            buttonReset();
            Button clickButton = sender as Button;
            clickButton.Background = System.Windows.Media.Brushes.Green;
            selectedAnswer = clickButton.Content.ToString();



        }

        private void answerButton(object sender, RoutedEventArgs e)
        {
            //checking if the user selected an option first
            if (selectedAnswer == string.Empty)
            {
                //display message
                MessageBox.Show("please select an answer!");

                return;
            }
            if (selectedAnswer == questions[currentQuestionIndex].correctAnswer)
            {
                score += 5;

            }
            currentQuestionIndex++;
            loadQuestions();

        }
    }
}



        
    

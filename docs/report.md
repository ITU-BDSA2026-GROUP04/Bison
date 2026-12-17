# Design and Architecture of *Bison*

## Domain Model

<figure id="fig:Domain Model" data-latex-placement="H">
<embed src="./Diagrams/DomainModel.pdf" style="width:110.0%" />
<figcaption>Domain Model</figcaption>
</figure>

**Author** is a user within the Bison application. The class inherits
from ASP.NET Core's `IdentityUser<int>` which contains login, password
hash and email attributes (shown as UserName and Email in the diagram).
The Author model additionally has `XP`, `Level` and how much `XP` is
needed to reach the next level (`NextLevelXP`).\
**Post** is the shared base for all Post related classes. It has a
`Text` string and `TimeStamp`, as well as exactly one author. Proposal,
Observation and Comment are all subclasses of Post. In addition
Observation has an optional `imageURL`.\
**Taxons** are a species which is identified by `dwc_TaxonID`, from the
Darwin Core standard, as well as an optional common name,
`VernicularName`. The taxons form a hierarchy with one or no parent,
where each parent can have either zero or more children. Taxon has a
method `isSubTaxon` which walks up the tree. This is used by the Dafny
filter, to showcase the observations linked to a taxon and all of its
subtaxons.\

## Architecture --- In the small

<figure id="fig:Illustration of Onion Architecture"
data-latex-placement="H">

<figcaption>Illustration of Onion Architecture</figcaption>
</figure>

### The Onion Architecture

With usage of the Onion Architecture, all external services, databases
and user interfaces wrap around the Domain Model to form layers. Each
layer is only aware of sublayers within, and thereby unaware of exterior
layers. All dependencies only point inward and are illustrated as arrows
on the diagram. The main goal being to simplify testing the core and
keep business rules separate from technical
details. [@OnionArchitecture]

### Reflection {#sec:onion-reflection}

The interfaces (`IPostRepository` and `IObservationService`) are placed
in an improper layer, since the Web has to reference Infrastructure to
get the view models.\
`PostRepository` contains logic to award XP, but should only store and
fetch data. Meaning that all XP logic should be moved to a method in
Author.\
If given more time, the interfaces would have been moved to a more
appropriate layer, thereby in accordance with exemplary Onion
Architecture

The test folders are also split up by layer, however note that the UI
test lives outside the solution file because it requires to be run
alone.

## Architecture of deployed application

The diagram illustrates the architecture of our deployed application.

<figure id="fig:deployment" data-latex-placement="H">
<embed src="./Diagrams/deployment-diagram.pdf" />
<figcaption>Deployment diagram</figcaption>
</figure>

It follows a client-server architectural pattern where the server
component is implemented as a web application that gets deployed to the
Azure App Service.

Whenever a Client wants access to the Bison web application, it does so
by sending HTTPS requests through their web browser, to the Azure App
Service. The App Service starts the application with the optional
Startup command dotnet Bison.Web.dll and processes the HTTPS requests by
reading or writing the requested data from or to bison.db.\

## User activities

This diagram exemplifies the differentiating journeys between an
authorized and an unauthorized user.

<figure id="fig:User Activity" data-latex-placement="H">

<figcaption>Full user activity diagram</figcaption>
</figure>

An **unauthorized** user can view the complete public timeline, an
author's timeline, observation details and filtered observations. The
user can navigate to the login page where they will be prompted to
either login or register, both options can also be done with GitHub.
Invalid logins redirects user back to the login page. Once logged in or
registered the user enters the authorized state. About Me and My
Observations are the only pages completely inaccessible to an
unauthorized user.\
When a user is **authorized** they get access to everything that an
unauthorized user has access to along with additional features, such as;
Posting an observation, Commenting and Proposing on observations as well
as the AboutMe page where all information about the the users account
can be found. Lastly, the user can also logout which redirects them to
the front page.

## Sequence of functionality calls through Bison

**Diagram and description**\
This diagram represents the functionality of our program, from when an
arbitrary user enters the webpage, until the full functionality is
available. Throughout the various program procedures, the shown webpage
will render accordingly[^2].\

<figure id="fig:sequence" data-latex-placement="H">
<embed src="./Diagrams/SequenceDiagram.pdf" />
<figcaption>Sequence of functionality diagram</figcaption>
</figure>

Throughout the various procedure calls, the program will run several
checks, ensuring reliable outputs. Some core functionalities implemented
are checks such as `User.Identity.IsAuthenticated`, hence the
functionality and rendering of the webpage differentiation depends on
whether this check is validated or not. In addition, this check also
covers authorization.\
This check will be called when a user accesses the root endpoint and
sends an https get request.\
`ImageUrl.IsValid` is short for the implementation in which we ensure
that a user inserted URL is either an http or https, in order to
validate a correct rendering of the chosen image.\
When the image URL or Model is invalid, the program calls `GetAllTaxons`
and `GetObservations`, as illustrated, when the user sends an https
`get` request. This is marked as Reload Page in the diagram for the sake
of simplicity. In accordance to the returns, the page will return
observations as well as the observation form with an error message.\
In conclusion, the diagram reflects the intended procedure flow of our
program through our application.\

## Own feature

### Description

We chose to introduce an XP-based leveling system in our application, as
our extended feature. In this system, a user's XP and consequently their
level is linked to their activity regarding created observations,
comments and proposals. These levels assert according titles beside an
user's username. A user's XP is incremented by 10 for each observation
they create, and 5 for comments and proposals.\
The AboutMe page shows the user their current Level, as well as the XP
needed to reach the succeeding one. This encourages activity while
showcasing levels between the users, thereby adding a degree of
gamification to the application.\

### Implementation and interactions with other features

Within `Author`, the `XP` variable is created, and therefrom the
correspondent `level` and `NextLevelXP` is derived.\
`PostRepository` is responsible for incrementing XP within the methods
createObservation, createComment and createProposal. With SaveChanges(),
the proper XP is saved simultaneously with the post in the database.
Furthermore, Service adds the level to ObservationViewModel, which makes
the level visible on the web pages.\
The `Pages` holds the classes Public, UserTimeline, ObservationDetail
and FilteredObservation, which in interaction displays the achieved
level, as well as showcasing the XP and XP-progress bar in the AboutMe
page.

### Process and reflection

When approaching the development process of an additional feature, we
held a group meeting to exchange ideas, which led us to the final
decision of this XP-level system. We found this implementation to be
beneficial, hence its a rather simple concept with the possibility of
additional expansions, pending on whether the time had allowed it.\
However, due to time constraints, we decided to prioritize other topics
like security and tests, hence considering these components more
important. Therefore, the additional feature did not reach full
potential, however the result did uphold satisfaction in accordance with
our own estimate and main priorities.\

# Process

## Team work

### Project board and unresolved tasks

\
The image shown in Figure [6](#fig:projectboard){reference-type="ref"
reference="fig:projectboard"} is a snapshot of our Bison project board
right before submitting the assignment. There are some unresolved tasks
due to time constraints and prioritizing other tasks.\

<figure id="fig:projectboard" data-latex-placement="H">
<img src="./Images/Project board.png" style="width:100.0%" />
<figcaption>Project board right before submitting</figcaption>
</figure>

*Implement AuthorRepository and AuthorService*\
The AboutMe page calls BisonDBContext directly, which conflicts with the
Onion Architecture and increases coupling. This is intended to be
refactored, so AuthorRepository and AuthorService is made similar to the
implementation of PostRepository and ObservationService.\
*Timestamp is incorrect*\
Timestamp is one hour behind, due to using utc time. This is intended to
be recalculated for the user view.\
*Delete account doesn't work as intended*\
The 'Forget Me' button on the AboutMe page has no functionality. It is
intended to be able to delete / anonymize an account so all
related/written Posts will have author set as 'deleted user'. When
deleting an account, the user will be logged out of *Bison*.\
*Add license on pictures*\
Users should be able to choose a license from a drop-down menu when
uploading an image. The chosen license will be visible under the
observation.\
*Enable automatic code formatting*\
We want to implement automatic code formatting in Rider to improve code
readability, collaboration and maintainability.\
*Automate certain project management tasks*\
We want to implement automatic issue labeling. This implementation was
attempted, but did not work properly and had to be re-rolled, which is
why the issue is not resolved.\
*Missing workflows for release and executables*\
We are missing workflows for release and executables. This was
discovered last minute due to miscommunication and the issue being
marked done even though acceptance criteria were not met.\

### Flow of activities

We have had different approaches to the flow of activity during this
project, since we needed to learn how to collaborate efficiently. At
first, we worked together on most tasks; making simple issues and
merging directly into main. As the project progressed, we distributed
the tasks between group members, however going over the code at the
group meetings. Further in the project, we slowly began to integrate
pull requests. Towards the end of the project we still had a few
unresolved tasks left. Therefore, we enforced usage of marking issues
with labels, acceptance criteria and user stories. In addition, we
implemented pull requests, such that group members could review the code
at home, thereby finishing the tasks more efficiently. This is also what
we viewed as the most effective and transparent way to work together.\

<figure id="fig:Activity diagram of process flow"
data-latex-placement="H">
<embed src="./Diagrams/Team Work Diagram.pdf" />
<figcaption>Activity diagram of the process</figcaption>
</figure>

The diagram illustrates the typical flow from creating an issue to
merging the changes into main. The diagram is based on the process at
the end of the project, see Figure
 [7](#fig:Activity diagram of process flow){reference-type="ref"
reference="fig:Activity diagram of process flow"}[^3]. We created the
issues together and assigned a member to be responsible for the task,
thereby becoming the developer. When the code for the particular task
was done, the developer would create a pull request, after which the
GitHub workflow would automatically build and test the project. If the
build and test were successful, the remaining members would review the
code. When all or at least the majority of the members had approved the
pull request, the developer were to merge it into main and mark the
issue done.

## How to make Bison work locally

**Prerequisite**

- Git

- .Net 8

**How to run the program**\
Open a terminal and navigate to a chosen directory. From there, clone
the repository by running this command:

    git clone https://github.com/ITU-BDSA2026-GROUP04/Bison.git

Navigate to the root of the directory which is Bison

    cd Bison

Restore the application:

    dotnet restore

Now you should see that the restore succeeded, then build the
application:

    dotnet build

Now you should see that the build succeeded, then run the application:

    dotnet run --project src/Bison.Web

After running the command, the terminal will then show information about
the application, hereby where *Bison* is hosted. Copy the link where
'Now listening on: 'https://localhost:\<port\>" is displayed. Then paste
the link into a browser. You should now see the front page of *Bison*.\
Shut down *Bison* by pressing CTRL+C

When running Bison locally, it is not possible to sign in via GitHub.
This is because a setup of client-id and client secret is necessary for
this to be an option. We have chosen not to make the secrets visible in
the public repository due to security reasons as it contains sensitive
data. To log in via GitHub, visit the deployed *Bison* application.

## How to run test suite locally

In order to run all the tests sucessfully in the test suite, Playwright
has to be installed. Remember to close the application before
installing/running the tests by pressing CTRL + C.

To install Playwright, use the following commands from the root
directory:

    pwsh test/Bison.Web.EndToEnd.Test/bin/Debug/net8.0/playwright.ps1 install
    dotnet build
    pwsh test/Bison.Web.UI.Test/bin/Debug/net8.0/playwright.ps1 install chromium

PowerShell needs to be downloaded in order to install Playwright, see
the official documentation for downloading PowerShell
[here](https://learn.microsoft.com/da-dk/powershell/scripting/install/install-powershell?view=powershell-7.6).[@Microsoft]\
When Playwright is successfully installed, run all the tests except the
UI test with the following command in the same terminal.

    dotnet test

You should now see a total of 83 successfully run tests.\
The UI test is not in the bison.sln file. This is because the app has to
be running for the test to succeed. First run the app:

    dotnet run --project src/Bison.Web

Then open a new terminal, navigate to the root directory where you have
stored Bison and run the UI test:

    dotnet test test/Bison.Web.UI.Test

now you should see 1 successfully run test.\

### Description of the test suite

We have mainly focused on testing the interaction between the different
components in our program. This is done by implementing integration
tests for both the infrastructure- and the web-layer and implementing an
end-to-end test which simulates possible user activities. In addition to
that, we have implemented a few unit tests and UI tests.\
The integration tests focus primarily on ensuring that the
`BisonDBContext`, `PostRepository` and `ObservationService` interacts as
intended and ensures that the user sees the correct data on the
application. This entails storing, retrieving and validating the data,
testing that the new feature is integrated correctly, and that the usage
of the filtering function is correct.

Furthermore, we test the access control for authorized and unauthorized
users for get- and post-requests, and that the pages show the intended
data.\
The End-to-End test checks several user interactions across the system
that altogether makes up one complete software flow. Thereby ensuring
that the user, among other things, can register, see observations,
comment, gain XP and level up as well as overall accessibility on the
different web pages.\
The UI test focuses on access control, specifically correct rendering
for a user, according to their authentication or lack there of. This
means, that an unauthenticated and unauthorized user cannot see the form
for posting observations, and that when logged in, the then
authenticated and authorized user will be able to see it.\
The unit tests focuses on the author, and thereby ensuring that the new
feature works as intended. Additionally, we have tested that the Public-
and UserTimeline-page shows the correct information.\

### Limitations and deferred test cases

The test suite validates the most important parts of the code, as
described above. The coverage of the program is 85,5%, this indicates
that the program is well covered, but does not ensure that all cases
have been tested.\
To ensure a better allocation of the test cases and types, we should
have made a prioritized list of the tests, so that the important tests
were under shared responsibility and thereby guaranteed to be
implemented.\
If we had more time, we would focus on the following test-cases, to
ensure that the program works as intended:

- Invalid input when posting is not possible (UI & Integration).

- Unauthorized user cannot post comments and proposals (UI)

- User logging out can no longer Post (UI / End-to-end)

- Fuzz test (End-to-end)

- Bison.Infrastructure methods (Unit)

- Taxon method: `isSubTaxon(Taxon ancestor)` (Unit)

- Axe coverage on all webpages (End-to-end)

# Ethics

## License

**MIT License**\
We decided to use the MIT license for our project. This was due to this
licenses' focus on freedom for developers. Thereby, this includes
further alteration and distribution of our software, while retaining the
original license text and copyright notice, ensuring we as the authors,
to get appropriate exposure. Additionally, this also ensures that we as
developers, are not held responsible for damages, such as hostile bugs,
should it occur that the code is copied and taken usage of.
[@MITLicence]

[^1]: additionally: kien-1912

[^2]: The diagram is made in Visual Paradigm and with inspiration from
    the UML \@Classroom book [@UMLBook]

[^3]: The diagram is made in Visual Paradigm and with inspiration from
    the UML \@Classroom book [@UMLBook]

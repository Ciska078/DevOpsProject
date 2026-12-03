# DevOpsProject

This Repository contains practical work for the DevOps Module.



# Team Members

Developer: Ciska Jongeneel 



# Social Contract

* C# in Visual Studio 
* The Agile Methodology will be used throughout this project. 



# Meetings

* Every Wednesday at 11.30 practical and lecture classes will be attended. 
* If I am unable to attend an email must be sent to the lecturer.
* Notes must be taken during class to record information and tasks.



# Communication

* Communication during class times.
* Email the lecturer if necessary. 



# Agile Way of Working

* Create a project schedule, which includes personal deadlines.
* Break down tasks into manageable chunks.
* Prioritise features from most to least important.
* Divide tasks into sprints.
* Create user story boards.
* Update the scrum board based on progress.
* Work to complete a feature, then move on to the next.
* Introduce and adapt to project changes when necessary.
* All practical work including features and bugfixes must be committed to the repository using GitHub. These Commits must contain clear messages.
* Each sprint will be completed before the deadline. 
* At the end of each sprint, reflect on what went well and what could have been done better. 
* Ask for help if needed.



# Estimating Story Points

The Fibonacci sequence will be used to estimate the complexity of each user story. Story points will consist of 1,2,3,5. The least complex task will be assigned 1 and the most complex will be assigned 5. The rating can be adjusted after each sprint to reflect the change of complexity.  



# Definition of Ready

* User requirements are clearly defined. 
* User stories have been assigned story points.
* Potential risks are identified.
* Acceptance criteria is defined.



# Definition of Done

* User requirements have been implemented
* Deployment has been thoroughly tested.
* Branches have been merged into the Main branch.
* The project is successfully deployed.



# Branching Strategy

GitHub Flow is used as the branching strategy for this project. As this is a single-developer project, a separate developer branch would add unnecessary complexity. Instead, this branching strategy allows each feature to be developed on a separate feature branch, e.g. feature/testing-branch. These branches are merged into the main branch through a pull request. 



# WorkFlow

The workflow was implemented in dotnet (.NET), using a workflow dotnet template. Prepare, build, test, package, and deploy were added to the template. The workflow runs when changes are pushed to main branch or the features/authentication branch. These include the unit tests IsValidPin_ReturnTrue and IsValidPin_ReturnFalse on the features/authentication branch.

* Prepare: by fetching all dependencies
* Build: compiles files for execution
* Test: Run the units tests
* Package: publish the package for use in a drop folder
* Deploy: uploads the files



# Security Measures
Dependabot Alerts are enabled to monitor .NET dependencies for security vulnerabilities and will provide these alerts when vulnerabilities are identified. A dependabot.yml file was added and configured to scan the project dependencies weekly on Wednesdays. 

The .gitignore file is updated to exclude environment and security files from being committed to the repository. 

# Owasp Code Security 
In the features/pin-owasp branch the IsCorrectPin method was updated with regular expressions to ensure that the pin number contains exactly four digits. Error handling was already configured with messages displayed to inform the user whether then PIN entered is correct or incorrect. 



# SBOM
An automated SBOM workflow was created to track and create an updated inventory list of project dependencies. The workflow automates this security feature by running automatically when changes are pushed to the main branch.

The SBOM is generated in SPDX JSON format, which is the standard format for SBOM artefacts representing the current updated dependency inventory. Dependabot will then scan these dependencies for vulnerabilities. 



# Auto-Document
XML documentation comments were used within the C# code to describe the functionality of the class and its methods. The /// syntax was used including tags such as `<summary>`, `<param>` and `<returns>` to provide detailed descriptions and ensure readability for anyone accessing or reviewing the code. 



# Logging 
Logging provides real-time visibility into system performance and processes, enabling effective troubleshooting. Logs identify process events, which allows developers to identity errors and behaviour as these occur. 

C# Logging records events and potential errors during program execution. Logging messages includes identifying when the application starts and the behaviour of the system when the user enters their PIN number. 

Debug Logging is enabled to provide additional log files containing information about how the GitHub Actions runner performs its tasks. These identify performance and troubleshooting errors within workflows such as the automated SBOM and unit tests. 

Workflow Command for GitHub actions were added to the dotnet.yml file. This includes a debug command indicating when unit testing begins and a notice command indicating when all unit tests have been completed. This was verified by rerunning all the workflows and viewing these log messages in the Test section of the Build task.  



# Code Analysis
SonarLint was enabled to perform code static code analysis and identify code quality issues. The warnings displayed in the error list were resolved.
The following steps were taken:

  1.	Moved the Program class into a namespace.
  2.	Added xml summary between namespace and program to describe the purpose of the system.
  3.	Added static keyword to the Program.
  4.	Removed all warnings from the error list.







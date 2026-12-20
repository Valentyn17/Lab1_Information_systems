# Matchday • лабораторна № 2
Скопіюй terraform у корінь репозиторію біля Dockerfile. Додай terraform/ до кореневого .dockerignore, щоб локальний стан не копіювався в Docker-образ. Використовуй окремий AWS-профіль lab2, регіон eu-north-1, наявний ключ Lab_work та стандартну VPC з типовими публічними підмережами. Сервер t3.micro, диск і публічна IPv4-адреса можуть тарифікуватися.

## PowerShell у каталозі terraform
Виконуй по одній команді. Перевір, що змінні середовища AWS з іншими ключами не задані.

    aws sts get-caller-identity --profile lab2
    terraform init
    terraform fmt
    terraform validate
    terraform plan -out=lab2.tfplan

Очікувано дві нові сутності — aws_instance.web і aws_security_group.web. Перевір Project=Lab2 на обох. Збережений план виконується без додаткового запиту. Якщо все збігається, виконай:

    terraform apply lab2.tfplan
    terraform output

Зроби знімки плану та результату apply. Старий сервер залиш зупиненим. Для нового EC2 відкрий Connect → EC2 Instance Connect → Public IPv4 → ubuntu. Порт 22 відкрито для цього регіонального сервісу. Прямий SSH з ПК не дозволено. В Ubuntu дочекайся завершення ініціалізації:

    sudo cloud-init status --wait
    sudo docker ps

Якщо образ публічний, обидва контейнери мають стартувати автоматично. Якщо пакет приватний, на новому сервері один раз виконай:

    sudo docker login ghcr.io -u Valentyn17
    sudo /usr/local/bin/start-matchday

На запит Password введи чинний GitHub PAT classic тільки з read:packages, який не було розкрито. Не вставляй його в команду, скріншот, Terraform чи Git. Docker може зберегти дані входу у файлі root на EC2. Watchtower отримує доступ до цього файлу та Docker socket, що дає широкі права на сервері. Використовуй окремий навчальний сервер. Зміна облікових даних може потребувати повторного створення Watchtower.

    sudo docker ps
    sudo docker logs --tail 30 watchtower
    curl -fsS http://localhost/api/matches

За помилки перевір sudo tail -80 /var/log/cloud-init-output.log. У разі помилки AccessDenied перевір назву забороненої дії та ресурс. Не додавай AdministratorAccess. Якщо apply завершився частково, збережи стан і створи новий план після виправлення.

## Перевірка CI/CD
Відкрий URL із terraform output у браузері та зроби знімок. Зміни заголовок Pages/Index.cshtml, надішли коміт у master або main. Перевір успіх Lab1 GHCR, зачекай 60–120 секунд, онови сторінку та збережи результат і логи Watchtower. Перевір terraform plan повторно. Зміна коду сторінки не повинна змінити інфраструктуру. Вибирається найновіший образ Ubuntu 24.04, тому поява нового AMI згодом може спричинити заміну інстансу.

## Завершення
З того самого каталогу виконай terraform destroy, перевір дві сутності, введи yes. Збережи підсумок і перевір EC2 та диски. Команда terraform state list має повернути порожній список. Не видаляй локальний стан до завершення. У Git додай main.tf, userdata.sh, README.md, .gitignore, .gitattributes, .terraform.lock.hcl і змінений кореневий .dockerignore. Додатковий GitHub Actions для Terraform не налаштовано.

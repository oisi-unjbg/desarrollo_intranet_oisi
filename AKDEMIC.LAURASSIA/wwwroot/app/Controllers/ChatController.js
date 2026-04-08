app.controller("ChatController", function (readParameters, $scope, $http) {

    $scope.SectionId = readParameters.get("s");
    $scope.ChatId = readParameters.get("ch") || null;
    $scope.ListMessages = "";
    $scope.activeItem = null;
    var cantMsg = 0;
    $scope.HasMsgRemng = false;

    NProgress.configure({
        parent: '.conversation-block',
        showSpinner: true,
        speed: 300
    });

    $http.get("/web/chat/section/students", { params: { s: $scope.SectionId } })
        .then(function (result) {
            $scope.ListStudents = result.data;
            $scope.GoToChat();
        })
        .catch(function (result) {
        });

    $http.get("/web/chat/section/teachers", { params: { s: $scope.SectionId } })
        .then(function (result) {
            $scope.ListTeachers = result.data;
            $scope.GoToChat();
        })
        .catch(function (result) {
        });

    $scope.GetOtherMsg = function () {
        $scope.isLoadding = true;
        NProgress.start();
        $http.get("/web/chat/message/past/list", { params: { ch: $scope.Chat.chatId, cant: cantMsg } })
            .then(function (result) {
                $scope.HasMsgRemng = result.data.catnRmng;
                angular.forEach(result.data.messages, function (obj, key) {
                    $scope.ListMessages.unshift(obj);
                    NProgress.set(0.5);
                });
                NProgress.done();
                cantMsg += $scope.ListMessages.length;
                $scope.isLoadding = false;
                $(".box-courses")[0].scrollTop = 1;
            })
            .catch(function (result) {
            });
    };

    $scope.getMessages = function (UserId, item) {
        if ($scope.activeItem === item) {
            ScrollBottom();
            var Try = 0;
            ScrollBottom();
            return;
        }
        $scope.ListMessages = [];
        cantMsg = 0;
        $scope.activeItem = item;
        $(".box-courses")[0].scrollTop = 1;
        NProgress.start();
        $scope.isLoadding = true;
        $http.get("/web/chat/get", {
            params: { ct: UserId, s: $scope.SectionId }
        }).then(function (result) {
            $scope.Chat = result.data;
            item.chatId = $scope.Chat.chatId;
            $http.get("/web/chat/message/list", {
                params: { ch: $scope.Chat.chatId }
            }).then(function (result) {
                NProgress.set(0.4);
                NProgress.done();
                $scope.HasMsgRemng = result.data === "" ? false : result.data.catnRmng;
                $scope.ListMessages = result.data === "" ? [] : result.data.messages;
                cantMsg += $scope.ListMessages.length;
                ScrollBottom();
                $scope.isLoadding = false;
            }).catch(function (messages) {
            });
        }).error(function (result) {
            $http.get("/web/chat/create", {
                params: { ct: UserId, s: $scope.SectionId }
            }).then(function (result) {
                $scope.Chat = result.data;
                item.chatId = $scope.Chat.chatId;
                $scope.HasMsgRemng = false;
                $scope.ListMessages = [];
                NProgress.set(0.4);
                NProgress.done();
                $scope.isLoadding = false;
            }).catch(function (result) {
            });
        });

        var Try = 0;

        function ScrollBottom() {
            setInterval(scroll, 200);
        }

        function scroll() {
            if (Try === 0) {
                Try = 1;
                $(".box-courses").animate({ scrollTop: $(".box-courses")[0].scrollHeight - $(".box-courses").height() }, 'slow');
            }
        }
    };


    connection.on("NewMessage", function (UserId, Text, Fecha, Nombre, Picture, ChatId, Time, Date, Url) {
        angular.forEach($scope.ListStudents, function (obj, key) {
            if (obj.chatId === ChatId) {
                obj.lMessage.lastMessage = Text;
                obj.lMessage.dateLastMsg = Fecha;
                obj.lMessage.timeLastMsg = Time;
                $scope.$apply();
            }
        });
        angular.forEach($scope.ListTeachers, function (obj, key) {
            if (obj.chatId === ChatId) {
                obj.lMessage.lastMessage = Text;
                obj.lMessage.dateLastMsg = Fecha;
                obj.lMessage.timeLastMsg = Time;
                $scope.$apply();
            }
        });

        if ($scope.Chat !== undefined && $scope.Chat.chatId === ChatId) {
            $scope.ListMessages.push({ 'contenido': Text, 'nombre': Nombre, 'chatId': ChatId, 'userId': UserId, 'time': Date, 'foto': Picture });
            $scope.$apply();
            $(".box-courses").animate({ scrollTop: $(".box-courses")[0].scrollHeight - $(".box-courses").height() }, 'slow');
        }
    });

    connection.on("SuccessSend", function (UserId, Text, Fecha, Nombre, Picture, ChatId, Time, Date) {
        angular.forEach($scope.ListStudents, function (obj, key) {
            if (obj.chatId === ChatId) {
                obj.lMessage.lastMessage = Text;
                obj.lMessage.dateLastMsg = Fecha;
                obj.lMessage.timeLastMsg = Time;
                $scope.$apply();
            }
        });
        angular.forEach($scope.ListTeachers, function (obj, key) {
            if (obj.chatId === ChatId) {
                obj.lMessage.lastMessage = Text;
                obj.lMessage.dateLastMsg = Fecha;
                obj.lMessage.timeLastMsg = Time;
                $scope.$apply();
            }
        });

        if ($scope.Chat !== null && $scope.Chat.chatId === ChatId) {
            $scope.ListMessages.push({ 'contenido': Text, 'nombre': Nombre, 'chatId': ChatId, 'userId': UserId, 'time': Date, 'foto': Picture });
            $scope.$apply();
            $(".box-courses").animate({ scrollTop: $(".box-courses")[0].scrollHeight - $(".box-courses").height() }, 'slow');
        }
    });

    connection.on("UserDisconnected", function (userId) {
        angular.forEach($scope.ListStudents, function (obj, key) {
            if (obj.userId === userId) {
                obj.state = true;
                return;
            }
        });

        angular.forEach($scope.ListTeachers, function (obj, key) {
            if (obj.userId === userId) {
                obj.state = true;
                return;
            }
        });
        $scope.$apply();
    });

    connection.on("UserConnected", function (userId) {
        angular.forEach($scope.ListStudents, function (obj, key) {
            if (obj.userId === userId) {
                obj.state = false;
                return;
            }
        });

        angular.forEach($scope.ListTeachers, function (obj, key) {
            if (obj.userId === userId) {
                obj.state = false;
                return;
            }
        });
        $scope.$apply();
    });

    $scope.GoToChat = function () {
        if ($scope.ChatId !== null) {
            angular.forEach($scope.ListStudents, function (obj, key) {
                if (obj.userId === $scope.ChatId) {
                    $scope.getMessages($scope.ChatId, obj);
                    return;
                }
            });
            angular.forEach($scope.ListTeachers, function (obj, key) {
                if (obj.userId === $scope.ChatId) {
                    $scope.getMessages($scope.ChatId, obj);
                    return;
                }
            });
        }
    };

    $scope.sendMessage = function (msg, AlumnoId, ContactId, SectionId) {
        if (msg.length > 0) {

            var data = {
                //message: {
                Message: msg,
                EmisorId: AlumnoId,
                ReceptorId: ContactId,
                SectionId: SectionId,
                ChatId: $scope.Chat.chatId
                //}
            };

            $scope.txtMessage = "";

            $http({
                method: 'POST',
                url: '/web/chat/message/post',
                data: _app.functions.toFormData(data),
                headers: { 'Content-Type': undefined }
            }).then(function () {
            }).catch(function () {
            });
        }
    };
});
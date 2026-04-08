app.controller("MessageController", function (readParameters, $scope, $http) {

    $scope.loading = true;
    $scope.isSearching = false;
    $scope.ListTemp = null;
    $scope.ListStudents = null;
    $scope.ListTeachers = null;
    $scope.isStudentsSearching = false;
    $scope.isTeacherSearching = false;
    $scope.SectionId = readParameters.get("s")
    $scope.ChatId = readParameters.get("ch") || null;

    $scope.CurrentChatId = null;
    $scope.CurrentUserId = null;


    $scope.ListMessages = "";
    $scope.activeItem = null
    var cantMsg = 0;

    $scope.HasUsersRemng = true;
    $scope.HasStudentsRemng = true;
    $scope.HasTeachersRemng = true;
    $scope.HasMsgRemng = false;

    NProgress.configure({
        parent: '.conversation-block',
        showSpinner: true,
        speed: 300
    });

    $http.get("/web/admin/messages/all").then(function (result) {
        $scope.ListChats = result.data;
        $scope.loading = false;
        $scope.GoToChat();
    }).catch(function (result) {
    })

    $scope.$watchGroup(['isStudentsSearching', 'isTeacherSearching'], function () {
        if (!$scope.isStudentsSearching && !$scope.isTeacherSearching) {
            $scope.isSearching = false;
            $(".list-users")[0].scrollTop = $(".list-users")[0].scrollTop - 30;
        }
    });

    $scope.$watchGroup(['HasStudentsRemng', 'HasTeachersRemng'], function () {
        if (!$scope.isSearching && !$scope.HasStudentsRemng && !$scope.HasTeachersRemng) {
            $scope.HasUsersRemng = false;
        }
    });

    $scope.SearchUsers = function () {

        if ($scope.searchUser == '') {
            $scope.ListChats = $scope.ListTemp;
            $scope.ListTemp = null;
            $scope.ListStudents = null;
            $scope.ListTeachers = null;
            $scope.$apply();
            return;
        }

        $scope.isSearching = true;
        if ($scope.ListTemp == null) {
            $scope.ListTemp = $scope.ListChats;
            $scope.ListChats = null;
        }

        $scope.ListStudents = null;
        $scope.ListTeachers = null;
        $(".list-users")[0].scrollTop = 1;

        $scope.isStudentsSearching = true;
        $scope.isTeacherSearching = true;


        $http.get("/web/admin/messages/students/get", {
            params: { q: $scope.searchUser }
        }).then(function (result) {
            $scope.ListStudents = result.data;
            $scope.isStudentsSearching = false;
        }).catch(function (result) {
        });

        $http.get("/web/admin/messages/teachers/get", {
            params: { q: $scope.searchUser }
        }).then(function (result) {
            $scope.ListTeachers = result.data;
            $scope.isTeacherSearching = false;
        }).catch(function (result) {
        })
    }

    $scope.GetOtherUsers = function () {
        $scope.isSearching = true;

        $scope.isStudentsSearching = true;
        $scope.isTeacherSearching = true;

        $http.get("/web/admin/messages/students/get", {
            params: { q: $scope.searchUser, c: $scope.ListStudents.length }
        }).then(function (result) {
            if (result.data == null || result.data.length == 0) {
                $scope.HasStudentsRemng = false;
            }
            angular.forEach(result.data, function (obj, key) {
                $scope.ListStudents.push(obj)
            })
            $scope.isStudentsSearching = false;
        }).catch(function (result) {
        })

        $http.get("/web/admin/messages/teachers/get", {
            params: { q: $scope.searchUser, c: $scope.ListTeachers.length }
        }).then(function (result) {
            if (result.data == null || result.data.length == 0) {
                $scope.HasTeachersRemng = false;
            }
            angular.forEach(result.data, function (obj, key) {
                $scope.ListTeachers.push(obj)
            })
            $scope.isTeacherSearching = false;
        }).catch(function (result) {
        });
    }

    $scope.GetOtherMsg = function () {

        $scope.isLoadding = true;
        NProgress.start();
        $http.get("/web/admin/messages/past/list", {
            params: { ch: $scope.Chat.chatId, cant: cantMsg }
        }).then(function (result) {
            $scope.HasMsgRemng = result.data.catnRmng;
            angular.forEach(result.data.messages, function (obj, key) {
                $scope.ListMessages.unshift(obj)
                NProgress.set(0.5);
            })
            NProgress.done();

            cantMsg += $scope.ListMessages.length;
            $scope.isLoadding = false;

            $(".box-courses")[0].scrollTop = 1;
        }).catch(function (result) {
        });
    }

    $scope.serachMessagesChat = function (UserId) {

        if ($scope.isSearching) {
            return;
        }

        $scope.ListMessages = [];
        $scope.searchUser = "";
        cantMsg = 0;
        $(".box-courses")[0].scrollTop = 1;
        NProgress.start();
        $scope.isLoadding = true;
        $scope.CurrentUserId = UserId;

        $http.get("/web/admin/messages/create", {
            params: { ct: UserId }
        }).then(function (chat) {
            $scope.Chat = chat.data;
            $scope.CurrentChatId = chat.data.chatId;

            if ($scope.activeItem === chat.data) {
                ScrollBottom()
                var Try = 0;
                ScrollBottom()
                return
            };

            var exists = false;

            angular.forEach($scope.ListTemp, function (obj, key) {
                if (!exists) {
                    if (obj.userId == chat.data.userId) {
                        exists = true;
                    }
                }
            });

            if (exists == false) {
                $scope.ListTemp.unshift(chat.data);
            }

            $scope.ListChats = $scope.ListTemp;
            $scope.ListTemp = null;
            $scope.activeItem = chat.data
            NProgress.set(0.4);
            NProgress.done();
            $scope.isLoadding = false

            $scope.ListStudents = null;
            $scope.ListTeachers = null;

            $(".list-users")[0].scrollTop = 1;

            $http.get("/web/admin/messages/list", {
                params: { ch: chat.data.chatId }
            }).then(function (result) {
                NProgress.set(0.4);
                NProgress.done();
                $scope.HasMsgRemng = result.data.catnRmng;
                $scope.ListMessages = result.data.messages;
                cantMsg += $scope.ListMessages.length;
                ScrollBottom()
                $scope.isLoadding = false
                return;
            }).catch(function (messages) {
                return;
            });
        }).catch(function (chat) {
        });

        var Try = 0;

        function ScrollBottom() {
            setInterval(scroll, 200);
        };

        function scroll() {
            if (Try == 0) {
                Try = 1;
                $(".box-courses").animate({ scrollTop: $(".box-courses")[0].scrollHeight - $(".box-courses").height() }, 'slow')
            }
        };
    };

    function search(list, userId) {
        angular.forEach($scope.ListTemp, function (obj, key) {
            if (obj.userId == userId) {
                return true;
            }
            return false;
        });
    };

    $scope.getMessages = function (chatId, item) {
        if ($scope.activeItem === item) {
            ScrollBottom()
            var Try = 0;
            ScrollBottom()
            return;
        }

        $scope.ListMessages = [];
        cantMsg = 0;
        $scope.activeItem = item
        $(".box-courses")[0].scrollTop = 1;
        NProgress.start();
        $scope.isLoadding = true
        $scope.CurrentChatId = chatId;
        $scope.CurrentUserId = item.userId;

        $http.get("/web/admin/messages/list", {
            params: { ch: chatId }
        }).then(function (result) {
            NProgress.set(0.4);
            NProgress.done();
            $scope.HasMsgRemng = result.data.catnRmng;
            $scope.ListMessages = result.data.messages;
            cantMsg += $scope.ListMessages.length;
            ScrollBottom()
            $scope.isLoadding = false
            return;
        }).catch(function (messages) {
            return;
        });

        var Try = 0;

        function ScrollBottom() {
            setInterval(scroll, 200);
        };

        function scroll() {
            if (Try == 0) {
                Try = 1;
                $(".box-courses").animate({ scrollTop: $(".box-courses")[0].scrollHeight - $(".box-courses").height() }, 'slow')
            }
        };
    };

    connection.on("NewMessage", function (UserId, Text, Fecha, Nombre, Picture, ChatId, Time, Date, Url) {
        if ($scope.CurrentChatId == ChatId) {
            $scope.ListMessages.push({ 'contenido': Text, 'nombre': Nombre, 'chatId': ChatId, 'userId': UserId, 'time': Date, 'foto': Picture });
            $scope.$apply();
            $(".box-courses").animate({ scrollTop: $(".box-courses")[0].scrollHeight - $(".box-courses").height() }, 'slow')
        }
    });

    connection.on("SuccessSend", function (UserId, Text, Fecha, Nombre, Picture, ChatId, Time, Date) {
        if ($scope.CurrentChatId == ChatId) {
            $scope.ListMessages.push({ 'contenido': Text, 'nombre': Nombre, 'chatId': ChatId, 'userId': UserId, 'time': Date, 'foto': Picture });
            $scope.$apply();
            $(".box-courses").animate({ scrollTop: $(".box-courses")[0].scrollHeight - $(".box-courses").height() }, 'slow')
        }
    });

    connection.on("UserDisconnected", function (userId) {
        angular.forEach($scope.ListChats, function (obj, key) {
            if (obj.userId == userId) {
                obj.state = false;
                return;
            }
        });

        angular.forEach($scope.ListTemp, function (obj, key) {
            if (obj.userId == userId) {
                obj.state = false;
                return;
            }
        });
        $scope.$apply();
    });

    connection.on("UserConnected", function (userId) {
        angular.forEach($scope.ListChats, function (obj, key) {
            if (obj.userId == userId) {
                obj.state = true;
                return;
            }
        });

        angular.forEach($scope.ListTemp, function (obj, key) {
            if (obj.userId == userId) {
                obj.state = true;
                return;
            }
        });
        $scope.$apply();
    });

    $scope.GoToChat = function () {
        if ($scope.ChatId != null) {
            angular.forEach($scope.ListStudents, function (obj, key) {
                if (obj.userId == $scope.ChatId) {
                    $scope.getMessages($scope.ChatId, obj);
                    return;
                }
            });
            angular.forEach($scope.ListTeachers, function (obj, key) {
                if (obj.userId == $scope.ChatId) {
                    $scope.getMessages($scope.ChatId, obj);
                    return;
                }
            });
        }
    };

    $scope.sendMessage = function (msg, AlumnoId) {
        $scope.message = {};
        $scope.message.message = msg;
        $scope.message.emisorId = AlumnoId;
        $scope.message.receptorId = $scope.CurrentUserId;
        $scope.message.chatId = $scope.CurrentChatId;
        $scope.txtMessage = "";
        if (msg.length > 0 && $scope.CurrentChatId != null) {
            $http.post("/web/admin/messages/post", JSON.stringify($scope.message)).success(function (result) {
            }).error(function (result) {
            })
        }
    };
})
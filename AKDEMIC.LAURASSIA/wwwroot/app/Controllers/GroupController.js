app.controller('GroupController', function (readParameters, $scope, $http) {
    $scope.GroupId = readParameters.get("gr") || null;

    $scope.DeleteGroup = function (Answer, SubTitle, Title, Id) {
        var title = Title;
        var subtitle = SubTitle;
        var answer = Answer;
        var url = "/web/group/delete?gr=" + Id + "&s=" + $scope.SectionId;
        swal({
            title: title,
            text: subtitle,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: answer,
            closeOnConfirm: false
        },
            function (isconfirm) {
                if (isconfirm)
                    document.location.href = url;
            });
    };

    $http.get("/web/group/list", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.ListGroups = result.data;
    }).catch(function (result) {
        $scope.ListGroups = "";
    });
});

app.controller('AddGroupController', function (readParameters, $scope, $http) {
    $scope.SectionId = readParameters.get("s");
});

app.controller('EditGroupController', function (readParameters, $scope, $http) {
    $scope.SectionId = readParameters.get("s");
    $scope.GroupId = readParameters.get("gr");
});

app.controller('ChatGroupController', function (readParameters, $scope, $http) {
    $scope.SectionId = readParameters.get("s");
    $scope.GroupId = readParameters.get("gr");
    $scope.ListMessages = [];
    $scope.ListFiles = [];
    $scope.description = '';
    var cantMsg = 0;
    var cantFiles = 0;
    $scope.HasMsgRemng = false;
    $scope.HasFileRemng = false;

    NProgress.configure({
        parent: '.conversation-block',
        showSpinner: true,
        speed: 300
    });

    $http.get("/web/group/get", {
        params: { gr: $scope.GroupId }
    }).then(function (result) {
        $scope.Group = result.data;
    }).catch(function (result) {
    });

    $http.get("/web/group/user/list", {
        params: { gr: $scope.GroupId }
    }).then(function (result) {
        $scope.ListUsers = result.data;
    }).catch(function (result) {
    });

    $scope.getMessages = function () {
        cantMsg = 0;
        NProgress.start();
        NProgress.set(0.4);
        $scope.isLoadding = true;
        $http.get("/web/group/message/list", {
            params: { gr: $scope.GroupId }
        }).then(function (result) {
            NProgress.set(0.4);
            NProgress.done();
            $(".box-courses")[0].scrollTop = 1;
            $scope.HasMsgRemng = result.data.catnRmng;
            $scope.ListMessages = result.data.messages;
            cantMsg += $scope.ListMessages.length;
            ScrollBottom();
            $scope.isLoadding = false;
        }).catch(function (messages) {
            NProgress.set(0.4);
            NProgress.done();
            $scope.isLoadding = false;
        });
        var Try = 0;
        function ScrollBottom() {
            var myVar = setInterval(scroll, 200);
        }
        function scroll() {
            if (Try === 0) {
                Try = 1;
                $(".box-courses").animate({ scrollTop: $(".box-courses")[0].scrollHeight - $(".box-courses").height() }, 'slow');
            }
        }
    };
    $scope.getMessages();

    $scope.getFiles = function () {
        $http.get("/web/group/file/list", {
            params: { gr: $scope.GroupId }
        }).then(function (result) {
            $scope.HasFileRemng = result.data.catnRmng;
            $scope.ListFiles = result.data.files;
            cantFiles += $scope.ListFiles.length;
            ScrollBottom();
        }).catch(function (result) {
        });
        var Try = 0;
        function ScrollBottom() {
            var myVar = setInterval(scroll, 200);
        }
        function scroll() {
            if (Try === 0) {
                Try = 1;
                $(".list-files").animate({ scrollTop: 0 }, 'slow');
            }
        }
    };
    $scope.getFiles();

    $scope.GetOtherMsg = function () {
        $http.get("/web/group/message/list", {
            params: { gr: $scope.GroupId, cant: cantMsg }
        }).then(function (result) {
            $scope.HasMsgRemng = result.data.catnRmng;
            result.data.messages.reverse();
            angular.forEach(result.data.messages, function (obj, key) {
                $scope.ListMessages.unshift(obj);
                $(".box-courses")[0].scrollTop = 27;
                $scope.$apply;
            });
            cantMsg += $scope.ListMessages.length;
        }).catch(function (result) {
        });
    };

    $scope.SubmitFile = function () {
        var fd = new FormData();
        var file = document.getElementById("input-file-now");
        fd.append("file", file.files[0]);
        fd.append("gr", $scope.GroupId);
        fd.append("description", $scope.description);
        $http.post("/web/group/file/post", fd, {
            withCredentials: true,
            headers: { 'Content-Type': undefined },
            transformRequest: angular.identity
        }).then(function (result) {
            toastr.success(result.data.message, result.data.title);
            $('.dropify-clear').click();
            $scope.isSubmitting = false;
            $scope.description = '';
        }).catch(function (result) {
            toastr.error(result.data.message, result.data.title);
            $scope.isSubmitting = false;
        });
    };

    $scope.downloadFile = function (grf, refe, fileName, url) {
        window.open(`${window.location.origin}/web/group/file/download?grf=${grf}`, "_blank");
    };

    $scope.deleteFile = function (id, Title, Body, ButtonOK, ButtonCancel) {
        swal({
            title: Title,
            text: Body,
            type: "info",
            showCancelButton: true,
            confirmButtonColor: "#0072B1",
            confirmButtonText: ButtonOK,
            cancelButtonText: ButtonCancel,
            closeOnConfirm: true
        }, function () {
            var fd = new FormData();
            fd.append("id", id);
            $http.post("/web/group/file/eliminar", fd, {
                headers: { 'Content-Type': undefined }
            }).then(function (result) {
                toastr.success(result.data.message, result.data.title);
                $('.dropify-clear').click();
                $scope.isSubmitting = false;
            }).catch(function (result) {
                toastr.error(result.data.message, result.data.title);
                $scope.isSubmitting = false;
            });
        });
    };

    connection.on("NewMessageG", function (UserId, Text, TextForNotify, Fecha, Nombre, Picture, GroupId, Date, Url) {
        if ($scope.GroupId === GroupId) {
            $scope.ListMessages.push({ 'message': Text, 'name': Nombre, 'groupId': GroupId, 'emisorId': UserId, 'date': Fecha, 'foto': Picture });
            $scope.$apply();
            $(".box-courses").animate({ scrollTop: $(".box-courses")[0].scrollHeight - $(".box-courses").height() }, 'slow');
        }
    });

    connection.on("SuccessSendG", function (UserId, Text, Fecha, Nombre, Picture, GroupId, Date) {
        if ($scope.GroupId === GroupId) {
            $scope.ListMessages.push({ 'message': Text, 'name': Nombre, 'groupId': GroupId, 'emisorId': UserId, 'date': Fecha, 'foto': Picture });
            $scope.$apply();
            $(".box-courses").animate({ scrollTop: $(".box-courses")[0].scrollHeight - $(".box-courses").height() }, 'slow');
        }
    });

    connection.on("NewFileUpload", function (Id, Username, Fecha, NameFile, Reference, Description, GroupId, Url, Owner) {
        if ($scope.GroupId === GroupId) {
            $scope.ListFiles.unshift({
                id: Id,
                userName: Username,
                dateTime: Fecha,
                fileName: NameFile,
                reference: Reference,
                description: Description,
                owner: Owner,
                url: Url
            });
            $scope.$apply();
            $(".list-files").animate({ scrollTop: 0 }, 'slow');
        }
    });

    connection.on("DeleteFile", function (id, GroupId) {
        if ($scope.GroupId === GroupId) {
            for (var i = 0; i < $scope.ListFiles.length; i++) {
                if ($scope.ListFiles[i].id === id) {
                    $scope.ListFiles.splice(i, 1);
                    $scope.$apply();

                }
            }
        }
    });

    connection.on("UserDisconnected", function (userId) {
        angular.forEach($scope.ListUsers, function (obj, key) {
            if (obj.userId === userId) {
                obj.state = false;
            }
        });
        $scope.$apply();
    });

    connection.on("UserConnected", function (userId) {
        angular.forEach($scope.ListUsers, function (obj, key) {
            if (obj.userId === userId) {
                obj.state = true;
            }
        });
        $scope.$apply();
    });

    $scope.GetOtherFiles = function () {
        $http.get("/web/group/file/list", {
            params: { gr: $scope.GroupId, cant: cantFiles }
        }).then(function (result) {
            $scope.HasFileRemng = result.data.catnRmng;
            angular.forEach(result.data.files, function (obj, key) {
                $scope.ListFiles.push(obj);
                $scope.$apply;
            });
            ScrollBottom();
            cantFiles += $scope.ListFiles.length;
        }).catch(function (result) {
        });
        var Try = 0;
        function ScrollBottom() {
            var myVar = setInterval(scroll, 200);
        }
        function scroll() {
            if (Try === 0) {
                Try = 1;
                $(".list-files").animate({ scrollTop: $(".list-files")[0].scrollHeight }, 'slow');
            }
        }
    };

    $scope.sendMessage = function (AlumnoId, SectionId, GroupId, msg) {
        if (msg.length > 0 && GroupId.length > 0) {

            var data = {
                viewModel: {
                    Message: msg,
                    EmisorId: AlumnoId,
                    SectionId: SectionId,
                    GroupId: GroupId
                }
            };

            $scope.txtMessage = "";

            $http({
                method: 'POST',
                url: '/web/group/message/post',
                data: _app.functions.toFormData(data),
                headers: { 'Content-Type': undefined }
            }).then(function () {
            }).catch(function () {
            });
        }
    };
});
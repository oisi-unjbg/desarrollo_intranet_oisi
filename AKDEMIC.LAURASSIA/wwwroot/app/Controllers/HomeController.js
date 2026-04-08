app.controller('AnnouncementController', function ($scope, $http) {

    $http.get("/web/Announcement/ListGeneralAnnouncement").then(function (result) {
        $scope.listGeneralAnnouncement = result.data;
    }).catch(function (result) {
        $scope.listGeneralAnnouncement = "";
    });
});

app.controller('ManualController', function ($scope, $http) {
    $http.get("/Manual/ListManuals").then(function (result) {
        $scope.Manuals = result.data;
    }).catch(function (result) {
        $scope.Manuals = "";
    });
});

app.controller('SupportController', function (readParameters, $scope, $http) {

    $scope.SectionId = readParameters.get("s");
    $scope.submitting = false;

    $http.get("/web/support/consulttype/list").then(function (result) {
        $scope.listConsultType = result.data;
    }).catch(function (result) {
        $scope.listConsultType = [];
    })

    $http.get("/web/user/info/courseinrole").then(function (result) {
        $scope.listCourses = result.data;
    }).catch(function (result) {
        $scope.listCourses = [];
    })

    $http.get("/web/support/question/list").then(function (result) {
        $scope.listQuestions = result.data;
    }).catch(function (result) {
        $scope.listQuestions = [];
    })

    $scope.SubmitForm = function () {
        $scope.submitting = true
        if ($scope.ConsultForm.$valid) {
            $('#ConsultForm').submit(function (e) {
                var formData = new FormData(this);
                $http.post("/web/support/save", formData, {
                    withCredentials: true,
                    headers: { 'Content-Type': undefined },
                    transformRequest: angular.identity
                }).then(function (result) {
                    $scope.submitting = false;
                    swal({
                        title: result.data.title,
                        text: result.data.message,
                        type: "success",
                        showCancelButton: false,
                        confirmButtonColor: "#66BB6A",
                        confirmButtonText: "Ok",
                        cancelButtonText: result.data.cancel,
                        closeOnConfirm: false
                    }, function () {
                        window.location.href = result.data.url;
                    });
                }).catch(function (result) {
                    $scope.submitting = false;
                    swal({
                        title: result.data.title,
                        text: result.data.message,
                        type: "error",
                        showCancelButton: false,
                        confirmButtonColor: "#EF5350",
                        confirmButtonText: "Ok",
                        closeOnConfirm: false
                    });
                })
                e.preventDefault();
            });
            $('#ConsultForm').submit();
        } else {
            $scope.submitted = true;
            $scope.submitting = false;
        }
    }

})

app.controller('ListDataMail', function (readParameters, $scope, $http) {

    $scope.OptionSelected = "";
    $scope.submitedFormCourse = false;

    $http.get("/web/user/info/courseinrole").then(function (result) {
        $scope.ListCourse = result.data;
    }).catch(function (result) {
        $scope.ListCourse = [];
    }).finally(function () {
        $("#select-student").select2();
    });

    $scope.loadSteps = function () {
        var form = $("#example-form");
        form.validate({
            errorPlacement: function errorPlacement(error, element) { element.before(error); },
            submit: {
                settings: {
                    inputContainer: '.form-group',
                    errorListClass: 'form-control-error',
                    errorClass: 'has-danger'
                }
            }, rules: {
                confirm: {
                    equalTo: "#password"
                }
            }
        });
        var foo = [];

        form.children("#example-numbers").steps({
            headerTag: "h3",
            bodyTag: "section",
            transitionEffect: "slideLeft",
            onStepChanging: function (event, currentIndex, newIndex) {
                return $scope.isValid();
            }, onFinishing: function (event, currentIndex) {
                return $scope.isValid();
            }, onFinished: function (event, currentIndex) {
                foo = [];
                $('#select-student :selected').each(function (i, selected) {
                    foo[i] = $(selected).val();
                });
                swal({
                    title: $("#title").val(),
                    text: $("#subtitle").val(),
                    type: 'info',
                    showCancelButton: true,
                    confirmButtonColor: '#3085d6',
                    cancelButtonColor: '#d33',
                    confirmButtonText: $("#answer").val(),
                    cancelButtonText: $("#CancelText").val(),
                    showLoaderOnConfirm: true
                }, function (isConfirm) {
                    if (isConfirm) {
                        if (foo.length < 1) {
                            swal($("#titleuser").val(), $("#subtitleuser").val(), 'warning');
                        }
                        else {
                            document.getElementById("example-form").submit();
                        }
                    } else {
                        swal($("#titlecancel").val(), $("#subtitlecancel").val(), "error");
                    }
                });
            }
        });

        $('.summernote').summernote({
            height: 200,
            focus: true
        });

        document.getElementById("#previous").innerHTML = $("#PreviousText").val();
        document.getElementById("#next").innerHTML = $("#NextText").val();
        document.getElementById("#finish").innerHTML = $("#FinishText").val();

        $http.get("/web/user/info/courseinrole").then(function (result) {
            $scope.ListCourse = result.data;
        }).catch(function (result) {
            $scope.ListCourse = [];
        }).finally(function () {
        });
    };

    $scope.sendEmail = function () {
    };

    $scope.GetStudets = function (SectionId) {
        $http.get("/web/section/list/users", {
            params: { s: SectionId }
        }).then(function (result) {
            $scope.ListStudets = result.data;
        }).catch(function (result) {
            $scope.ListStudets = [];
        }).finally(function () {
            $("#select-student").select2();
        });
    };

    $scope.isValid = function () {
        $scope.submitedFormCourse = true;
        $scope.$apply();
        return $scope.FormCourse.$valid;
    }

    $scope.pressNext = function () {
        $scope.submitedFormCourse = true;
        $scope.$apply();
    }

    $scope.pressBack = function () {
        $scope.submitedFormCourse = false;
        $scope.$apply();
    }

    $scope.selectAll = function () {
        var list = [];
        for (var i = 0; i < $scope.ListStudets.length; i++)
            list.push($scope.ListStudets[i].email);
        $('#select-student').val(list).trigger('change');
    };
})

app.controller("ContactGroupController", function (readParameters, $scope, $http) {
    $scope.SectionId = readParameters.get("s");
    $scope.GroupId = readParameters.get("GroupId");
    $scope.ListMessages = [];
    $scope.ListFiles = [];
    var cantMsg = 0;
    var cantFiles = 0;
    $scope.HasMsgRemng = 1;
    $scope.HasFileRemng = 1;

    $(document).ready(function () {
        $('.dropify').dropify();
    });

    $http.get("/web/Course/GroupDetail", {
        params: { "GroupId": $scope.GroupId }
    }).then(function (result) {
        $scope.Group = result.data;
    }).catch(function () {
    });

    $http.get("/web/Group/GetUserGroups", {
        params: { "GroupId": $scope.GroupId }
    }).then(function (result) {
        $scope.ListUsers = result.data;
    }).catch(function (result) {
    });

    $scope.getMessages = function () {

        $(".box-courses")[0].scrollTop = 0;
        cantMsg = 0;
        $http.get("/web/Group/GetMessages", {
            params: { GroupId: $scope.GroupId }
        }).then(function (result) {
            if (result.data.catnRmng == "0")
                $scope.HasMsgRemng = 0;
            $scope.ListMessages = result.data.messages;
            cantMsg += $scope.ListMessages.length;
            ScrollBottom();
        }).catch(function (messages) {
        });

        var Try = 0;

        function ScrollBottom() {
            var myVar = setInterval(scroll, 200);
        }

        function scroll() {
            if (Try === 0) {
                Try = 1;
                $(".box-courses").animate({ scrollTop: $(".box-courses")[0].scrollHeight - $(".box-courses").height() }, 'slow')
            }
        }
    };

    $scope.getMessages();

    $scope.getFiles = function () {
        $http.get("/web/Group/GetFileGroups", {
            params: { "GroupId": $scope.GroupId }
        }).then(function (result) {
            if (result.data.catnRmng == "0")
                $scope.HasFileRemng = 0;
            $scope.ListFiles = result.data.files;
            cantFiles += $scope.ListFiles.length;
            ScrollBottom()
        }).catch(function (result) {
        });

        var Try = 0;

        function ScrollBottom() {
            var myVar = setInterval(scroll, 200);
        };

        function scroll() {
            if (Try === 0) {
                Try = 1;
                $(".list-files").animate({ scrollTop: 0 }, 'slow')
            }
        };
    }

    $scope.getFiles();

    $scope.GetOtherMsg = function () {
        $http.get("/web/Group/GetMessages", {
            params: { "GroupId": $scope.GroupId, "cant": cantMsg }
        }).then(function (result) {
            if (result.data.catnRmng == "0")
                $scope.HasMsgRemng = 0;
            angular.forEach(result.data.messages, function (obj, key) {
                $scope.ListMessages.unshift(obj)
                $(".box-courses")[0].scrollTop = 23
                $scope.$apply
            });
            cantMsg += $scope.ListMessages.length;
        }).catch(function (result) {
        });
    }


    $scope.newMessageRec = function (UserId, Text, Fecha, Nombre, MensajeId, GroupId, Date) {
        if ($scope.GroupId == GroupId) {
            $scope.ListMessages.push({ 'messageGroupId': MensajeId, 'message': Text, 'name': Nombre, 'groupId': GroupId, 'emisorId': UserId, 'date': Fecha });
            $scope.$apply();
            $(".box-courses").animate({ scrollTop: $(".box-courses")[0].scrollHeight - $(".box-courses").height() }, 'slow')
        }
    }


    $scope.SubmitFile = function () {
        var fd = new FormData();
        var file = document.getElementById("input-file-now");
        fd.append("file", file.files[0]);
        fd.append("GroupId", $scope.GroupId);

        $http.post("/web/Messages/SaveUploadedFile", fd, {
            withCredentials: true,
            headers: { 'Content-Type': undefined },
            transformRequest: angular.identity
        }).then(function (result) {
            if (result.data.type == "Error") {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "error",
                    showCancelButton: false,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: "Ok",
                    closeOnConfirm: true
                })
            }
            else if (result.data.type == "Success") {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "success",
                    showCancelButton: false,
                    confirmButtonColor: "#66BB6A",
                    confirmButtonText: "Ok",
                    closeOnConfirm: true
                })
            }
            $('.dropify-clear').click();
        }).catch(function (result) {
        });
    };

    $scope.connectUser = function (userId) {
        angular.forEach($scope.ListUsers, function (obj, key) {
            if (obj.userId == userId) {
                obj.state = 1;
            }
        })
        $scope.$apply();
    };

    $scope.onDisconnected = function (UserId) {
        angular.forEach($scope.ListUsers, function (obj, key) {
            if (obj.userId == UserId) {
                obj.state = 0;
            }
        })
        $scope.$apply();
    };

    $scope.newFileUpload = function (NameFile, Nombre, Fecha, GroupId, GroupFileId, Reference) {
        if ($scope.GroupId == GroupId) {
            $scope.ListFiles.unshift({ 'userName': Nombre, 'dateTime': Fecha, 'fileName': NameFile, 'reference': Reference, 'groupFileId': GroupFileId });
            $scope.$apply();
            $(".list-files").animate({ scrollTop: 0 }, 'slow')
        }
    };

    $scope.GetOtherFiles = function () {
        $http.get("/web/Group/GetFileGroups", {
            params: { "GroupId": $scope.GroupId, "cant": cantFiles }
        }).then(function (result) {
            if (result.data.catnRmng == "0")
                $scope.HasFileRemng = 0;
            angular.forEach(result.data.files, function (obj, key) {
                $scope.ListFiles.push(obj)
                $scope.$apply
            })
            ScrollBottom()
            cantFiles += $scope.ListFiles.length;
        }).catch(function (result) {
        });

        var Try = 0;

        function ScrollBottom() {
            var myVar = setInterval(scroll, 200);
        };

        function scroll() {
            if (Try == 0) {
                Try = 1;
                $(".list-files").animate({ scrollTop: $(".list-files")[0].scrollHeight }, 'slow')
            }
        };
    };

    $scope.sendMessage = function (AlumnoId, SectionId, GroupId, msg) {
        $http.get("/web/Messages/SendMessageToGroup", {
            params: { message: msg, alumnoId: AlumnoId, grupoId: GroupId, sectionId: SectionId }
        }).then(function (result) {
        }).catch(function (result) {
        });
    };
})
const toolbar = [
    ['style', ['bold', 'italic', 'underline', 'clear']],
    ['font', ['strikethrough', 'superscript', 'subscript']],
    ['fontsize', ['fontsize']],
    ['color', ['color']],
    ['para', ['ul', 'ol', 'paragraph']],
    ['insert', ['table', 'picture', 'link', 'video']],
    ['view', ['fullscreen', 'codeview']],
];

app.controller('ForumController', function (readParameters, $scope, $http) {
    $scope.ForumId = readParameters.get("f");
    $scope.Redirect = function (Url, Parameter) {
        window.location.href = Url + "=" + Parameter + "&s=" + $scope.SectionId;
    };

    $http.get("/web/forum/list", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listForums = result.data;
    }).catch(function (result) {
        $scope.listForums = [];
    });

    $scope.Remove = function (forumId, Title, Message, Button) {
        swal({
            title: Title,
            text: Message,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: Button,
            closeOnConfirm: true,
            showLoaderOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm) {
                $http.get("/web/forum/delete", {
                    params: { "f": forumId }
                }).then(function (result) {
                    var index = $scope.listForums.map(function (item) {
                        return item.forumId;
                    }).indexOf(forumId);
                    $scope.listForums.splice(index, 1);
                    $scope.apply;
                    return;
                }).catch(function (result) {
                    swal({
                        title: result.data.title,
                        text: result.data.message,
                        type: "error",
                        showCancelButton: false,
                        confirmButtonColor: "#EF5350",
                        confirmButtonText: "Ok",
                        closeOnConfirm: false,
                        showLoaderOnConfirm: true
                    });
                });
            }
        });
    };
});

app.controller('AddEditForumController', function (readParameters, $scope, $http) {

    $scope.forumId = readParameters.get("f");

    $scope.loadSummernote = function () {
        $('.summernote').summernote({
            popover: {
                image: [],
                link: [],
                air: []
            },
            toolbar: [
                ['style', ['bold', 'italic', 'underline', 'clear']],
                ['font', ['strikethrough', 'superscript', 'subscript']],
                ['fontsize', ['fontsize']],
                ['color', ['color']],
                ['para', ['ul', 'ol', 'paragraph']],
                ['insert', ['table', 'picture', 'link', 'video']],
                ['view', ['fullscreen', 'codeview']],
            ],
            maximumImageFileSize: 2 * 1024 * 1024, // 2 MB
            callbacks: {
                onImageUploadError: function (msg) {
                    swal({
                        title: "Información",
                        text: "La imagen debe pesar menos de 2MB",
                        type: "info",
                        showCancelButton: false,
                        confirmButtonColor: "#EF5350",
                        confirmButtonText: "Aceptar",
                        closeOnConfirm: false
                    });
                }
            },
            height: 150
        });
        $('.summernote').on("summernote.change", function (e) {
            if ($(".summernote").val().replace(/<\/?[^>]+(>|$)/g, "") == "")
                $scope.forum.description = null;
            else
                $scope.forum.description = $(".summernote").val();
            setInterval(function () { $scope.$apply(); }, 1);
        });
    };

    $scope.loadContents = function () {
        $http.get("/web/unit/listbysection", {
            params: { "s": $scope.SectionId }
        }).then(function (result) {
            $scope.listContents = result.data;
        }).catch(function (result) {
            $scope.listContents = [];
        });
    };

    $scope.initForum = function () {
        $scope.forum = {
            id: '',
            title: '',
            files: [],
            contentId: '',
            canEdit: true,
            isActive: true,
            description: '',
            dateEnd: moment(),
            dateBegin: moment(),
            qualification: true,
            sectionId: $scope.SectionId
        };
    };

    $scope.loadDatePicker = function () {

        (function ($) {
            if ($("#culture").val() == "en") {
                $('.datepicker').datetimepicker(_app.constants.datetimepickerEn);
            }
            else {
                $('.datepicker').datetimepicker(_app.constants.datetimepicker);
            }
            $('.datepicker').click(function () {
                var input = $('.datepicker');
                input.trigger('input');
                input.trigger('change');
            });

            if (moment().isBefore(moment($scope.forum.dateBegin))) {
                $("#date_begin").data("DateTimePicker").minDate(moment());
            } else {
                $("#date_begin").data("DateTimePicker").minDate(moment($scope.forum.dateBegin));
            }

            $("#date_begin").on("dp.change", function (e) {
                $('#date_end').data("DateTimePicker").minDate($('#date_begin').data("DateTimePicker").date());
                if ($(e.target).val() === '') {
                    $("#date_begin").val(e.oldDate._i);
                    $('#date_begin').datetimepicker('hide');
                }
                else {
                    $scope.forum.dateBegin = $(e.target).val();
                    $scope.$apply();
                }
                $scope.$apply();
            });
            $("#date_end").on("dp.change", function (e) {
                $('#date_begin').data("DateTimePicker").maxDate($('#date_end').data("DateTimePicker").date());
                if ($(e.target).val() === '') {
                    $("#date_end").val(e.oldDate._i);
                    $('#date_end').datetimepicker('hide');
                }
                else {
                    $scope.forum.dateEnd = $(e.target).val();
                    $scope.$apply();
                }
                $scope.$apply();
            });
        })(jQuery);
    };

    $scope.loadForum = function () {
        $http.get("/web/forum/get", {
            params: { "f": $scope.forumId, "s": $scope.SectionId }
        }).then(function (result) {
            $scope.forum = result.data;
        }).catch(function (result) {
            $scope.initForum();
        }).finally(function () {
            $scope.loadDatePicker();
            $scope.loadSummernote();

            $('#date_end').val($scope.forum.dateEndString);
            $('#date_begin').val($scope.forum.dateBeginString);
            $('.summernote').summernote('code', $scope.forum.description);
        });
    };

    $("#file").on("change", function (e) {
        if (e.target.files.length > 0) {

            for (var i = 0; i < e.target.files.length; i++) {
                $scope.forum.files.push({
                    file: e.target.files[i],
                    name: e.target.files[i].name
                });
            }

            $("#file").val(null);
            setInterval(function () { $scope.$apply(); }, 1);
        }
    });

    $scope.deleteFile = function (i) {
        if ($scope.forum.files[i].id == undefined || $scope.forum.files[i].id == '') {
            $scope.forum.files.splice(i, 1);
        }
        else {
            $scope.forum.files[i].deleted = true;
        }
    };

    $scope.submit = function () {

        if ($scope.forum.title == '' || $scope.forum.title == null) {
            $scope.forum.title = null;
            return;
        }
        if ($scope.forum.description == '' || $scope.forum.description == null) {
            $scope.forum.description = null;
            return;
        }
        if ($scope.forum.contentId == '' || $scope.forum.contentId == null) {
            $scope.forum.contentId = null;
            return;
        }
        if (moment($("#date_end").val(), "DD/MM/YYYY HH:mm:ss").isBefore(moment($("#date_begin").val(), "DD/MM/YYYY HH:mm:ss"))) {
            swal({
                title: "!Error!",
                text: "Ponga correctamente las fechas",
                type: "error",
                showCancelButton: false,
                confirmButtonColor: "#EF5350",
                confirmButtonText: "Aceptar",
                closeOnConfirm: false
            });
            return;
        } else if (moment($("#date_end").val(), "DD/MM/YYYY HH:mm:ss").isSame(moment($("#date_begin").val(), "DD/MM/YYYY HH:mm:ss"))) {
            swal({
                title: "!Error!",
                text: "Ponga correctamente las fechas",
                type: "error",
                showCancelButton: false,
                confirmButtonColor: "#EF5350",
                confirmButtonText: "Aceptar",
                closeOnConfirm: false
            });
            return;
        }

        $(".panel-bg input,select,button").attr("disabled", true);
        $('.summernote').summernote('disable');

        $scope.progressBar = 0;

        $http({
            method: 'POST',
            url: '/web/forum/teacher/add',
            data: _app.functions.toFormData($scope.forum),
            headers: { 'Content-Type': undefined },
            uploadEventHandlers: {
                progress: function (e) {
                    if (e.lengthComputable) {
                        $scope.progressBar = (e.loaded / e.total) * 100;
                        $scope.progressCounter = $scope.progressBar.toFixed(2);
                    }
                }
            },
        }).then(function (result) {
            _app.functions.alert('success', result.data.title, result.data.message, `/web/forum/teacher?s=${$scope.SectionId}`);
        }).catch(function (result) {
            $scope.progressBar = null;
            _app.functions.alert('error', result.data.title, result.data.message);
            $(".panel-bg input,select,button").attr("disabled", false);
            $('.summernote').summernote('enable');
        }).finally(function () {
            $scope.progressBar = null;
            $scope.loader(false);
        });
    };

    $scope.loader = function (status) {
        if (!status) {
            $("#loader").hide();
            return;
        }

        var loader = document.getElementById("loader");
        loader.style.height = loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.width = loader.parentNode.getBoundingClientRect().width + "px";
        loader.style.marginTop = "-" + loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.display = "block";
    };

    $scope.loadForum();
    $scope.loadContents();
});

app.controller('ForumDetailController', function (readParameters, $scope, $http, $sce) {
    $scope.ForumId = readParameters.get("f");
    $(document).ready(function () {
        $('.box-courses').perfectScrollbar();
    });
    $http.get("/web/forum/detail", {
        params: { "f": $scope.ForumId }
    }).then(function (result) {
        $scope.Forum = result.data;
    }).catch(function (result) {
        $scope.Forum = "";
    });

    $http.get("/web/forum/answers/list", {
        params: { "f": $scope.ForumId }, responseType: "text"
    }).then(function (result) {
        $scope.listAnswers = result.data;
        for (var i = 0; i < $scope.listAnswers.length; i++) {
            $scope.listAnswers[i].reply = false;
            $scope.listAnswers[i].edit = 0;
            if ($scope.listAnswers[i].rated === false)
                $scope.listAnswers[i].score = "-";
            else
                $scope.listAnswers[i].score = $scope.listAnswers[i].score.toFixed(2);
            for (var j = 0; j < $scope.listAnswers[i].answers.length; j++) {
                $scope.listAnswers[i].answers[j].edit = 0;
                if ($scope.listAnswers[i].answers[j].rated === false)
                    $scope.listAnswers[i].answers[j].score = "-";
                else
                    $scope.listAnswers[i].answers[j].score = $scope.listAnswers[i].answers[j].score.toFixed(2);
            }
        }

        $('.answerText').summernote({
            lang: lang,
            toolbar: toolbar,
            onChange: function () {
            },
            height: 200,
            maximumImageFileSize: 2 * 1024 * 1024, // 2 MB
            callbacks: {
                onImageUploadError: function (msg) {
                    swal({
                        title: "Información",
                        text: "La imagen debe pesar menos de 2MB",
                        type: "info",
                        showCancelButton: false,
                        confirmButtonColor: "#EF5350",
                        confirmButtonText: "Aceptar",
                        closeOnConfirm: false
                    });
                }
            }
        });
        $('.answerText').on("summernote.change", function (e) {
            if ($(".answerText").val().replace(/<\/?[^>]+(>|$)|&nbsp;/g, "").trim() === "")
                $("#text").prop("disabled", true);
            else
                $("#text").prop("disabled", false);
        });
        $('.answerText').trigger('summernote.change');
    }).catch(function (result) {
        $scope.listAnswers = [];
    });

    $scope.index = 0;
    $scope.open = function (index) {
        $scope.listAnswers[index].reply = true;
        $('.reply').summernote({
            lang: lang,
            toolbar: toolbar,
            height: 100,
            maximumImageFileSize: 2 * 1024 * 1024, // 2 MB
            callbacks: {
                onImageUploadError: function (msg) {
                    swal({
                        title: "Información",
                        text: "La imagen debe pesar menos de 2MB",
                        type: "info",
                        showCancelButton: false,
                        confirmButtonColor: "#EF5350",
                        confirmButtonText: "Aceptar",
                        closeOnConfirm: false
                    });
                }
            }
        });
    };

    $scope.files = [];

    $("#file").on("change", function (e) {
        if (e.target.files.length > 0) {

            for (var i = 0; i < e.target.files.length; i++) {
                $scope.files.push({
                    file: e.target.files[i],
                    name: e.target.files[i].name
                });
            }

            $("#file").val(null);
            setInterval(function () { $scope.$apply(); }, 1);
        }
    });

    $scope.deleteFile = function (i) {
        $scope.files.splice(i, 1);
    };

    $scope.attach = function () {
        $("#file").click();
    };

    $scope.Submit = function () {
        $("#text").prop("disabled", true);
        $('.answerText').summernote('disable');
        if ($(".answerText").val().replace(/<\/?[^>]+(>|$)|&nbsp;/g, "").trim() === "")
            $('.answerText').summernote('enable');
        var content = $('.answerText').val();


        var data = {
            Message: content,
            ForumId: $scope.ForumId,
            Files: $scope.files
        };

        $http({
            method: 'POST',
            url: '/web/forum/answer/add',
            data: _app.functions.toFormData(data),
            headers: { 'Content-Type': undefined },
            uploadEventHandlers: {
                progress: function (e) {
                    if (e.lengthComputable) {
                        $scope.progressBar = (e.loaded / e.total) * 100;
                        $scope.progressCounter = $scope.progressBar.toFixed(2);
                    }
                }
            }
        }).then(function (result) {
            if ($scope.listAnswers === null)
                $scope.listAnswers = [];
            if ($scope.listAnswers.length === 0)
                $scope.Forum.pages.push($scope.Forum.pages.length + 1);
            $scope.listAnswers.unshift({
                'forumChildId': result.data.id,
                'userId': result.data.userId,
                'userName': result.data.userName,
                'mensaje': result.data.mensaje,
                'reply': false,
                'dateView': result.data.dateView,
                'score': "-",
                'files': result.data.files,
                'photo': $scope.User.picture === null ? null : $scope.User.picture,
                'answers': []
            });
            if ($scope.listAnswers.length === 6) {
                $scope.listAnswers.splice(-1, 1);
                if ($scope.Forum.count % 5 === 0) {
                    $scope.Forum.pages.push($scope.Forum.pages.length + 1);
                }
            }
            $scope.Forum.count++;
            $scope.apply;
            $('.answerText').summernote('code', '');
            $(".note-editable").height(180);
            $('.answerText').summernote('enable');
            $scope.files = [];
        }).catch(function (result) {
            $("#text").prop("disabled", false);
            $('.answerText').summernote('enable');

            swal({
                title: result.data.title,
                text: result.data.body,
                type: "error",
                showCancelButton: false,
                confirmButtonColor: "#EF5350",
                confirmButtonText: "Ok",
                closeOnConfirm: false,
                showLoaderOnConfirm: true
            });
        });
    };
    $scope.cancel = function (index) {
        $scope.listAnswers[index].reply = false;
        $("#reply-" + index).summernote('code', '');
    };
    $scope.reply = function (index) {
        $("#reply-button-cancel-" + index).prop("disabled", true);
        $("#reply-button-send-" + index).prop("disabled", true);
        $("#reply-" + index).summernote('disable');

        if ($("#reply-" + index).val().replace(/<\/?[^>]+(>|$)|&nbsp;/g, "").trim() === "") {
            $("#reply-button-cancel-" + index).prop("disabled", false);
            $("#reply-button-send-" + index).prop("disabled", false);
            $("#reply-" + index).summernote('enable');
            return;
        }
        var content = $("#reply-" + index).val();

        var data = {
            Message: content,
            ForumId: $scope.ForumId,
            ParentId: $scope.listAnswers[index].forumChildId
        };

        $http({
            method: 'POST',
            url: '/web/forum/answer/add',
            data: _app.functions.toFormData(data),
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            if ($scope.listAnswers[index].answers === undefined)
                $scope.listAnswers[index].answers = [];
            $scope.listAnswers[index].answers.unshift({
                'forumChildId': result.data.id,
                'userId': result.data.userId,
                'photo': result.data.photo,
                'userName': result.data.userName,
                'mensaje': result.data.mensaje,
                'dateView': result.data.dateView,
                'score': "-"
            });
            $scope.listAnswers[index].show = true;
            $scope.apply;
            $("#reply-button-cancel-" + index).prop("disabled", false);
            $("#reply-button-send-" + index).prop("disabled", false);
            $("#reply-" + index).summernote('enable');
            $("#reply-" + index).summernote('code', '');
            $scope.listAnswers[index].reply = false;
        }).catch(function (result) {
            $("#reply-button-cancel-" + index).prop("disabled", false);
            $("#reply-button-send-" + index).prop("disabled", false);
            $("#reply-" + index).summernote('enable');

            swal({
                title: result.data.title,
                text: result.data.body,
                type: "error",
                showCancelButton: false,
                confirmButtonColor: "#EF5350",
                confirmButtonText: "Ok",
                closeOnConfirm: false,
                showLoaderOnConfirm: true
            });
        });
    };

    $scope.validate = function (index) {
        if (isNaN($scope.listAnswers[index].score))
            $scope.listAnswers[index].score = 0;
        if ($scope.listAnswers[index].score > 20)
            $scope.listAnswers[index].score = 20;
        if ($scope.listAnswers[index].score < 0)
            $scope.listAnswers[index].score = 0;
        $scope.listAnswers[index].score = Number($scope.listAnswers[index].score).toFixed(2);
    };

    $scope.save = function (index) {
        var data = {
            viewModel: {
                F: $scope.listAnswers[index].forumChildId,
                Q: $scope.listAnswers[index].score.replace(".", ",")
            }
        };

        $http({
            method: 'POST',
            url: '/web/forum/saveQualification',
            data: _app.functions.toFormData(data),
            headers: { 'Content-Type': undefined }
        }).then(function () {
            $scope.listAnswers[index].edit = 0;
        }).catch(function () {
            $scope.listAnswers[index].edit = 0;
        });
    };
    $scope.validateChild = function (index, index2) {
        if (isNaN($scope.listAnswers[index].answers[index2].score))
            $scope.listAnswers[index].answers[index2].score = 0;
        if ($scope.listAnswers[index].answers[index2].score > 20)
            $scope.listAnswers[index].answers[index2].score = 20;
        if ($scope.listAnswers[index].answers[index2].score < 0)
            $scope.listAnswers[index].answers[index2].score = 0;
        $scope.listAnswers[index].answers[index2].score = Number($scope.listAnswers[index].answers[index2].score).toFixed(2);
    };
    $scope.saveChild = function (index, index2) {

        var data = {
            viewModel: {
                F: $scope.listAnswers[index].answers[index2].forumChildId,
                Q: $scope.listAnswers[index].answers[index2].score.replace(".", ",")
            }
        };

        $http({
            method: 'POST',
            url: '/web/forum/saveQualification',
            data: _app.functions.toFormData(data),
            headers: { 'Content-Type': undefined }
        }).then(function () {
            $scope.listAnswers[index].answers[index2].edit = 0;
        }).catch(function () {
            $scope.listAnswers[index].answers[index2].edit = 0;
        });
    };
    $scope.load = function (page) {
        $scope.listAnswers = undefined;
        $scope.index = page - 1;
        $http.get("/web/forum/answers/list", {
            params: { "f": $scope.ForumId, "page": page - 1 }, responseType: "text"
        }).then(function (result) {
            $scope.listAnswers = result.data;
            for (var i = 0; i < $scope.listAnswers.length; i++) {
                $scope.listAnswers[i].reply = false;
                $scope.listAnswers[i].edit = 0;
                if ($scope.listAnswers[i].rated === false)
                    $scope.listAnswers[i].score = "-";
                else
                    $scope.listAnswers[i].score = $scope.listAnswers[i].score.toFixed(2);
                for (var j = 0; j < $scope.listAnswers[i].answers.length; j++) {
                    $scope.listAnswers[i].answers[j].edit = 0;
                    if ($scope.listAnswers[i].answers[j].rated === false)
                        $scope.listAnswers[i].answers[j].score = "-";
                    else
                        $scope.listAnswers[i].answers[j].score = $scope.listAnswers[i].answers[j].score.toFixed(2);
                }
            }
            $('.answerText').summernote({ lang: lang, toolbar: toolbar, onChange: function () { }, height: 180 });
            $('.answerText').on("summernote.change", function (e) {
                if ($(".answerText").val().replace(/<\/?[^>]+(>|$)|&nbsp;/g, "").trim() === "")
                    $("#text").prop("disabled", true);
                else
                    $("#text").prop("disabled", false);
            });
            $('.answerText').trigger('summernote.change');
        }).catch(function (result) {
            $scope.listAnswers = [];
        });
    };
    $scope.html = function (html) {
        return $sce.trustAsHtml(html);
    };
    $scope.delete = function (id, Title1, Title2, Title3, Message1, Message2, Message3, Button, ButtonCancel) {
        swal({
            title: Title1,
            text: Message1,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: Button,
            cancelButtonText: ButtonCancel,
            closeOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm) {
                $http.get("/web/forum/answer/delete", {
                    params: { "ForumChildId": id }
                }).then(function (result) {
                    $scope.listAnswers = undefined;
                    $http.get("/web/forum/answers/list", {
                        params: { "f": $scope.ForumId }, responseType: "text"
                    }).then(function (result) {
                        $scope.listAnswers = result.data;
                        for (var i = 0; i < $scope.listAnswers.length; i++) {
                            $scope.listAnswers[i].reply = false;
                            $scope.listAnswers[i].edit = 0;
                            if ($scope.listAnswers[i].rated === false)
                                $scope.listAnswers[i].score = "-";
                            else
                                $scope.listAnswers[i].score = $scope.listAnswers[i].score.toFixed(2);
                            for (var j = 0; j < $scope.listAnswers[i].answers.length; j++) {
                                $scope.listAnswers[i].answers[j].edit = 0;
                                if ($scope.listAnswers[i].answers[j].rated === false)
                                    $scope.listAnswers[i].answers[j].score = "-";
                                else
                                    $scope.listAnswers[i].answers[j].score = $scope.listAnswers[i].answers[j].score.toFixed(2);
                            }
                        }
                        $('.answerText').summernote({ lang: lang, toolbar: toolbar, onChange: function () { }, height: 200 });
                        $('.answerText').on("summernote.change", function (e) {
                            if ($(".answerText").val().replace(/<\/?[^>]+(>|$)|&nbsp;/g, "").trim() === "")
                                $("#text").prop("disabled", true);
                            else
                                $("#text").prop("disabled", false);
                        });
                        $('.answerText').trigger('summernote.change');
                    }).catch(function (result) {
                        $scope.listAnswers = [];
                    });
                }).catch(function (result) {
                });
            }
        })
    };
});
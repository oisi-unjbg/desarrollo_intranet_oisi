app.controller('HomeworkController', function (readParameters, $scope, $http) {
    $scope.SectionId = readParameters.get("s");

    $http.get("/web/homework/list", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listHomeworks = result.data;
    }).catch(function (result) {
        $scope.listHomeworks = [];
    });

    $scope.Remove = function (item, Title, Message, Button) {
        swal({
            title: Title,
            text: Message,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: Button,
            closeOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm) {
                $http.get("/web/homework/delete", {
                    params: { "h": item.id, "s": $scope.SectionId }
                }).then(function (result) {
                    swal({
                        title: result.data.title,
                        text: result.data.message,
                        type: "success",
                        showCancelButton: false,
                        confirmButtonColor: "#66BB6A",
                        confirmButtonText: "Ok",
                        closeOnConfirm: true
                    });
                    var index = $scope.listHomeworks.indexOf(item);
                    $scope.listHomeworks.splice(index, 1);
                    return;
                }).catch(function (result) {
                    swal({
                        title: result.data.title,
                        text: result.data.message,
                        type: "error",
                        showCancelButton: false,
                        confirmButtonColor: "#EF5350",
                        confirmButtonText: "Ok",
                        closeOnConfirm: false
                    });
                });
            }
        });
    };
});

app.controller('AddEditHomeworkController', function (readParameters, $scope, $http) {

    $scope.homeworkId = readParameters.get("h");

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
                $scope.homework.description = null;
            else
                $scope.homework.description = $(".summernote").val();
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
        $http.get("/web/evaluations/periodos", {
        }).then(function (result) {
            $scope.terms = result.data;
        }).catch(function (result) {
            $scope.terms = [];
        });
    };

    $scope.updateSections = function () {
        $http.get("/web/evaluations/buscar-examenes/secciones/get", {
            params: {
                "termId": $scope.termId
            }
        }).then(function (result) {
            $scope.sections = result.data;
        }).catch(function (result) {
            $scope.sections = [];
        });
    };

    $scope.loadOtherRubrics = function (id) {
        $http.get("/web/homework/rubrica/importar", {
            params: { "s": id }
        }).then(function (result) {
            $scope.otherRubrics = result.data;
        }).catch(function (result) {
            $scope.otherRubrics = [];
        });
    };

    $scope.initHomework = function () {
        $scope.homework = {
            id: '',
            title: '',
            attempts: 1,
            files: [],
            show: true,
            rubricType: 0,
            contentId: '',
            canEdit: true,
            isGroup: false,
            turnitin: false,
            description: '',
            fileExtension: 0,
            dateEnd: moment(),
            dateBegin: moment(),
            isRecovery: false,
            recoveryStudents : [],
            sectionId: $scope.SectionId,
            rubrics: [{
                id: "",
                score: 20,
                description: "General",
                details: [{
                    id: '',
                    score: 0,
                    description: 'Nivel 1',
                    deleted: false
                }, {
                    id: '',
                    score: 0,
                    description: 'Nivel 2',
                    deleted: false
                }],
                deleted: false
            }]
        };
        $scope.validRubric = true;
    };

    $scope.addRubric = function () {
        $scope.homework.rubrics.push({
            id: "",
            score: 0,
            description: "General",
            details: [{
                id: '',
                score: 0,
                description: 'Nivel 1',
                deleted: false
            }, {
                id: '',
                score: 0,
                description: 'Nivel 2',
                deleted: false
            }]
        });
        $scope.verifyRubrics();
    };

    $scope.setRubric = function (otherRubric) {

        $scope.homework.rubricType = otherRubric.rubricType;

        for (var i = $scope.homework.rubrics.length - 1; i >= 0; i--) {
            if ($scope.homework.rubrics[i].id == undefined || $scope.homework.rubrics[i].id == '') {
                $scope.homework.rubrics.splice(i, 1);
            }
            else {
                $scope.homework.rubrics[i].deleted = true;
            }
        }

        for (var i = 0; i < otherRubric.rubrics.length; i++) {

            var rubric = {
                id: '',
                score: otherRubric.rubrics[i].score,
                description: otherRubric.rubrics[i].description,
                details: []
            };

            for (var j = 0; j < otherRubric.rubrics[i].details.length; j++) {
                rubric.details.push({
                    id: '',
                    rubricItemId: '',
                    score: otherRubric.rubrics[i].details[j].score,
                    description: otherRubric.rubrics[i].details[j].description
                });
            }

            $scope.homework.rubrics.push(rubric);
        }
    };

    $scope.addDetail = function (rubric) {
        rubric.details.push({
            id: '',
            score: 0,
            description: '',
            deleted: false
        });

        $scope.verifyRubrics();
    };

    $scope.deleteRubric = function (index) {
        if ($scope.homework.rubrics[index].id == undefined || $scope.homework.rubrics[index].id == '') {
            $scope.homework.rubrics.splice(index, 1);
        }
        else {
            $scope.homework.rubrics[index].deleted = true;
            for (var i = $scope.homework.rubrics[index].details.length - 1; i >= 0; i--) {
                if ($scope.homework.rubrics[index].details[i].id == undefined || $scope.homework.rubrics[index].details[i].id == '') {
                    $scope.homework.rubrics[index].details[i].splice(i, 1);
                }
                else {
                    $scope.homework.rubrics[index].details[i].deleted = true;
                }
            }
        }

        $scope.verifyRubrics();
    };

    $scope.deleteDetail = function (rubric, index) {
        if (rubric.details[index].id == undefined || rubric.details[index].id == '') {
            rubric.details.splice(index, 1);
        }
        else {
            rubric.details[index].deleted = true;
        }
        $scope.verifyRubrics();
    };

    $scope.orderRubrics = function () {
        if ($scope.homework.rubricType == 1) {
            for (var i = 0; i < $scope.homework.rubrics.length; i++) {
                $scope.homework.rubrics[i].details.sort(function (a, b) {
                    if (a.score >= b.score) {
                        return 1;
                    }
                    else {
                        return -1;
                    }
                    return 0;
                });
            }
        }
    };

    $scope.verifyRubrics = function () {
        $scope.validRubric = true;
        $scope.homework.message = '';
        var total = 0;

        if ($scope.homework.rubricType == 1) {
            for (var i = 0; i < $scope.homework.rubrics.length; i++) {
                if ($scope.homework.rubrics[i].details.length == 0) {
                    $scope.homework.rubrics[i].details.push({
                        id: '',
                        score: 0,
                        description: ''
                    });
                    $scope.homework.rubrics[i].details.push({
                        id: '',
                        score: $scope.homework.rubrics[i].score,
                        description: ''
                    });
                }
            }

            for (var i = 0; i < $scope.homework.rubrics.length; i++) {

                if (!$scope.homework.rubrics[i].deleted) {

                    if ($scope.homework.rubrics[i].description == '' || $scope.homework.rubrics[i].description == null) {
                        $scope.validRubric = false;
                        $scope.homework.message = 'Hay campos no válidos.';
                    }

                    $scope.homework.rubrics[i].message = '';
                    var zero = false;
                    var max = 0;

                    for (var j = 0; j < $scope.homework.rubrics[i].details.length; j++) {

                        if (!$scope.homework.rubrics[i].details[j].deleted) {

                            if ($scope.homework.rubrics[i].details[j].description == '' || $scope.homework.rubrics[i].details[j].description == null) {
                                $scope.validRubric = false;
                                $scope.homework.rubrics[i].message = 'Hay campos no válidos.';
                            }

                            if (j != 0) {
                                if ($scope.homework.rubrics[i].details[0].score == $scope.homework.rubrics[i].details[j].score) {
                                    $scope.homework.rubrics[i].message = 'Los puntajes deben ser diferentes para cada nivel. ';
                                    $scope.validRubric = false;
                                }
                            }

                            if ($scope.homework.rubrics[i].details[j].score == 0) {
                                zero = true;
                            }

                            if ($scope.homework.rubrics[i].details[j].score > max) {
                                max = $scope.homework.rubrics[i].details[j].score;
                            }
                        }
                    }

                    if (!zero) {
                        $scope.homework.rubrics[i].message += 'Al menos un nivel debe tener puntaje 0. ';
                        $scope.validRubric = false;
                    }

                    $scope.homework.rubrics[i].score = max;
                    total += max;
                }
            }

            if (total != 20) {
                $scope.homework.message = 'El puntaje máximo posible no es 20.';
                $scope.validRubric = false;
            }
        }
        else {
            for (var i = 0; i < $scope.homework.rubrics.length; i++) {
                if (!$scope.homework.rubrics[i].deleted) {

                    if ($scope.homework.rubrics[i].description == '' || $scope.homework.rubrics[i].description == null) {
                        $scope.validRubric = false;
                        $scope.homework.message = 'Hay campos no válidos.';
                    }

                    if ($scope.homework.rubrics[i].score == 0) {
                        $scope.validRubric = false;
                        break;
                    } else {
                        total += $scope.homework.rubrics[i].score;
                    }
                }
            }

            if (total != 20) {
                $scope.homework.message = 'El puntaje máximo posible no es 20.';
                $scope.validRubric = false;
            }
        }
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

            if (moment().isBefore(moment($scope.homework.dateBegin))) {
                $("#date_begin").data("DateTimePicker").minDate(moment());
            } else {
                $("#date_begin").data("DateTimePicker").minDate(moment($scope.homework.dateBegin));
            }


            $("#date_begin").on("dp.change", function (e) {
                $('#date_end').data("DateTimePicker").minDate($('#date_begin').data("DateTimePicker").date());
                if ($(e.target).val() === '') {
                    $("#date_begin").val(e.oldDate._i);
                    $('#date_begin').datetimepicker('hide');
                }
                else {
                    $scope.homework.dateBegin = $(e.target).val();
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
                    $scope.homework.dateEnd = $(e.target).val();
                    $scope.$apply();
                }
                $scope.$apply();
            });
        })(jQuery);
    };

    $scope.loadHomework = function () {
        $http.get("/web/homework/get", {
            params: { "h": $scope.homeworkId, "s": $scope.SectionId }
        }).then(function (result) {
            $scope.homework = result.data;
        }).catch(function (result) {
            $scope.initHomework();
        }).finally(function () {

            $('#date_end').val($scope.homework.dateEndString);
            $('#date_begin').val($scope.homework.dateBeginString);
            $scope.loadDatePicker();
            $scope.loadSummernote();
            $scope.verifyRubrics();
            $('.summernote').summernote('code', $scope.homework.description);
            setInterval(function () { $scope.$apply(); }, 1);

            $scope.loadStudents();
        });
    };

    $("#file").on("change", function (e) {
        if (e.target.files.length > 0) {

            for (var i = 0; i < e.target.files.length; i++) {
                $scope.homework.files.push({
                    file: e.target.files[i],
                    name: e.target.files[i].name
                });
            }

            $("#file").val(null);
            setInterval(function () { $scope.$apply(); }, 1);
        }
    });

    $("#turnitin").on("change", function (e) {
        if (this.checked) {
            $scope.homework.fileExtension = 8;
            setInterval(function () { $scope.$apply(); }, 1);
        }
    });

    $scope.deleteFile = function (i) {
        if ($scope.homework.files[i].id == undefined || $scope.homework.files[i].id == '') {
            $scope.homework.files.splice(i, 1);
        }
        else {
            $scope.homework.files[i].deleted = true;
        }
    };

    $scope.verify = function () {
        $scope.homework.attempts = Math.round($scope.homework.attempts);
        if ($scope.homework.attempts > 9)
            $scope.homework.attempts = 9;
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

    $scope.submit = function () {

        if ($scope.homework.title == '' || $scope.homework.title == null) {
            $scope.homework.title = null;
            return;
        }
        if ($scope.homework.description == '' || $scope.homework.description == null) {
            $scope.homework.description = null;
            return;
        }
        if ($scope.homework.contentId == '' || $scope.homework.contentId == null) {
            $scope.homework.contentId = null;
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
        else if ($scope.homework.intent < 1) {
            swal({
                title: "!Error!",
                text: "La cantidad de intentos mínimo es 1",
                type: "error",
                showCancelButton: false,
                confirmButtonColor: "#EF5350",
                confirmButtonText: "Aceptar",
                closeOnConfirm: false
            });
            return;
        }
        if ($scope.homework.isRecovery && $scope.homework.recoveryStudents.length == 0) {
            swal({
                title: "!Error!",
                text: "No ha seleccionado alumnos a evaluar",
                type: "error",
                showCancelButton: false,
                confirmButtonColor: "#EF5350",
                confirmButtonText: "Aceptar",
                closeOnConfirm: false
            });
            return;
        }

        $(".form-horizontal input,select,button").attr("disabled", true);
        $('.summernote').summernote('disable');

        $scope.progressBar = 0;

        $http({
            method: 'POST',
            url: '/web/homework/teacher/add',
            data: _app.functions.toFormData($scope.homework),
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
            _app.functions.alert('success', result.data.title, result.data.message, `/web/homework/teacher?s=${$scope.SectionId}`);
        }).catch(function (result) {
            $scope.progressBar = null;
            _app.functions.alert('error', result.data.title, result.data.message);
            $(".form-horizontal input,select,button").attr("disabled", false);
            $('.summernote').summernote('enable');
        }).finally(function () {
            $scope.progressBar = null;
            $scope.loader(false);
        });
    };

    $scope.loadStudents = function () {
        $http.get(`/alumnos/${$scope.SectionId}`, {
        }).then(function (result) {
            $scope.students = result.data;
        }).catch(function (result) {
            $scope.students = [];
        });
    };

    $scope.loadModalStudents = function () {
        $("#add-student").modal("show");
    };

    $scope.studentClass = function (student) {
        if ($scope.homework.recoveryStudents == undefined)
            return "fa-plus";

        let index = $scope.homework.recoveryStudents.indexOf(student.id);
        if (index > -1) {
            return "fa-minus";
        }
        else {
            return "fa-plus";
        }
    };

    $scope.selectStudents = function (student) {
        if ($scope.homework.recoveryStudents == undefined)
            $scope.homework.recoveryStudents = [];

        let index = $scope.homework.recoveryStudents.indexOf(student.id);
        if (index > -1) {
            $scope.homework.recoveryStudents.splice(index, 1);
        }
        else {
            $scope.homework.recoveryStudents.push(student.id);
        }
    };

    $scope.switchRecovery = function () {
        $scope.homework.isGroup = false;
        if ($scope.homework.isRecovery) {

        }
    };

    $scope.loadHomework();
    $scope.loadContents();
    $scope.loadOtherRubrics();
});

app.controller('UploadHomeworkController', function (readParameters, $scope, $http, $sce) {

    $scope.homeworkId = readParameters.get("h");

    $http.get("/web/homework/get", {
        params: { "h": $scope.homeworkId, "s": $scope.SectionId }
    }).then(function (result) {
        $scope.homework = result.data;
    }).catch(function (result) {
        $scope.homework = null;
    });

    $scope.showAttempts = function () {
        $("#attempts").modal("show");
    };

    $scope.showQualification = function () {
        $("#qualification").modal("show");
    };

    $scope.showMembers = function () {
        $("#members").modal("show");
    };

    $scope.homeworkStudent = {
        files: [],
        homeworkId: $scope.homeworkId
    };

    $("#file").on("change", function (e) {
        if (e.target.files.length > 0) {

            if ($scope.homework.turnitin) {
                $scope.homeworkStudent.files = [];
            }

            for (var i = 0; i < e.target.files.length; i++) {

                var extension = e.target.files[i].name.split(".").slice(-1)[0];
                var filter = $("#file").attr("accept");

                if (filter == "" || filter.includes(extension)) {
                    $scope.homeworkStudent.files.push({
                        file: e.target.files[i],
                        name: e.target.files[i].name
                    });
                }
            }
            $("#file").val(null);
            setInterval(function () { $scope.$apply(); }, 1);
        }
    });

    $scope.deleteFile = function (i) {
        $scope.homeworkStudent.files.splice(i, 1);
    };

    $scope.sendHomework = function () {

        $(".form-horizontal input,select,button").attr("disabled", true);
        $scope.progressBar = 0;

        $http({
            method: 'POST',
            url: '/web/homework/upload',
            data: _app.functions.toFormData($scope.homeworkStudent),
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
            _app.functions.alert('success', result.data.title, result.data.message, `/web/homework?s=${$scope.SectionId}`);
        }).catch(function (result, a, b, c, d) {
            _app.functions.alert('error', result.data.title, result.data.message);
            $(".form-horizontal input,select,button").attr("disabled", false);
        });
    }

    $scope.html = function (html) {
        return $sce.trustAsHtml(html);
    };
});

app.controller('ListHomeworkUploadController', function (readParameters, $scope, $http) {

    $scope.homeworkId = readParameters.get("h");

    $scope.view = 0;
    //$scope.fileName = "";
    $scope.fileIndex = -1;
    $scope.studentIndex = 0;
    $scope.homeworkStudentIndex = 0;

    $scope.prevStudent = function () {
        $scope.studentIndex = $scope.studentIndex - 1;
        $scope.loadScores($scope.studentIndex);
    };

    $scope.nextStudent = function () {
        $scope.studentIndex = $scope.studentIndex + 1;
        $scope.loadScores($scope.studentIndex);
    };

    $scope.prevHomeworkStudent = function () {
        $scope.homeworkStudentIndex = $scope.homeworkStudentIndex - 1;
        $scope.select($scope.homeworkStudentIndex);
    };

    $scope.nextHomeworkStudent = function () {
        $scope.homeworkStudentIndex = $scope.homeworkStudentIndex + 1;
        $scope.select($scope.homeworkStudentIndex);
    };

    $http.get("/web/homework/get", {
        params: { "h": $scope.homeworkId, "s": $scope.SectionId }
    }).then(function (result) {
        $scope.homework = result.data;
    }).catch(function (result) {
        $scope.homework = null;
    });

    $http.get("/web/homework/list/uploads", {
        params: { "s": $scope.SectionId, "h": $scope.homeworkId }
    }).then(function (result) {
        $scope.listHomeworksUpLoad = result.data;
    }).catch(function (result) {
        $scope.listHomeworksUpLoad = [];
    });

    $scope.select = function (index) {
        $scope.file = undefined;
        $scope.homeworkStudentIndex = index;
        $scope.homeworkStudent = $scope.homeworkStudents[$scope.homeworkStudentIndex];

        if ($scope.homeworkStudents[$scope.homeworkStudentIndex].score != "-") {
            $scope.LoadGrades($scope.homeworkStudents[$scope.homeworkStudentIndex].id);
        }
        else {
            $scope.feedback = "";
            for (var i = 0; i < $scope.homework.rubrics.length; i++) {
                $scope.homework.rubrics[i].detailId = '';
                $scope.homework.rubrics[i].qualification = 0;
            }
        }

        if ($scope.homeworkStudent.files.length > 0) {
            $scope.fileIndex = 0;
            $scope.preview($scope.homeworkStudent.files[$scope.fileIndex].id, $scope.homeworkStudent.files[$scope.fileIndex].name, $scope.homeworkStudent.files[$scope.fileIndex].url, 0);
        }
        else {
            document.getElementById("noViewer").style.display = "none";
            document.getElementById("pdfViewer").style.display = "none";
            document.getElementById("officeViewer").style.display = "none";
            document.getElementById("fileviewerImg").style.display = "none";
        }

        $("#qualification").modal("show");
    };

    $scope.qualify = function () {
        var temp = {
            feedback: $scope.feedback,
            score: 0,
            scores: [],
            h: $scope.homeworkId,
            s: $scope.SectionId,
            file: $scope.file
        };
        var score = 0;
        for (var i = 0; i < $scope.homework.rubrics.length; i++) {
            score += $scope.homework.rubrics[i].qualification;
            var scoreRubric = {
                value: $scope.homework.rubrics[i].qualification.toString().replace(".", ","),
                rubricDetailId: $scope.homework.rubrics[i].detailId,
                id: $scope.homework.rubrics[i].id
            };
            $scope.homework.rubrics[i].qualification = 0;
            temp.scores.push(scoreRubric);
        }
        temp.score = score.toString().replace(".", ",");
        temp.homeworkStudentId = $scope.homeworkStudents[$scope.homeworkStudentIndex].id;

        $http({
            method: 'POST',
            url: '/Web/homework/scores/save',
            data: _app.functions.toFormData(temp),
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
            swal({
                title: result.data.title,
                text: 'La tarea ha sido calificada',
                type: 'success',
                confirmButtonColor: '#66BB6A'
            });
            $http.get("/web/homework/list/uploads", {
                params: { "s": $scope.SectionId, "h": $scope.homeworkId }
            }).then(function (result) {
                $scope.listHomeworksUpLoad = result.data;
            }).catch(function (result) {
                $scope.listHomeworksUpLoad = [];
            });

            $http.get("/web/homework/GetHomeworksStudent", {
                params: { "h": $scope.listHomeworksUpLoad[$scope.studentIndex].homeworkId, "st": $scope.listHomeworksUpLoad[$scope.studentIndex].id }
            }).then(function (result) {
                $scope.homeworkStudents = result.data;
            }).catch(function () {
                $scope.homeworkStudents = [];
            });
        }).catch(function (result) {
            swal({
                title: result.data.title,
                text: result.data.message,
                type: 'error',
                confirmButtonColor: '#66BB6A'
            });
        }).finally(function () {
        });

        $scope.view = 1;
    };

    $scope.rubricScore = function () {
        var score = 0;
        if ($scope.homework != null) {
            for (var i = 0; i < $scope.homework.rubrics.length; i++) {
                score += $scope.homework.rubrics[i].qualification;
            }
        }
        return score.toString().replace(".", ",");
    };

    $scope.downloadAll = function () {
        $("#download-all").prop("disabled", "true");
        $("#download-gif").css("display", "");
        $("#download-icon").css("display", "none");
        var request = new XMLHttpRequest();
        request.open('GET', "/web/homework/alumno/descarga-todo/" + $scope.homeworkId);
        request.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded; charset=UTF-8');
        request.responseType = 'blob';
        request.onload = function () {
            if (request.status === 200) {
                var disposition = request.getResponseHeader('content-disposition');
                var matches = /"([^"]*)"/.exec(disposition);
                var filename = matches !== null && matches[1] ? matches[1] : $scope.homework.title + ".zip";
                var blob = new Blob([request.response], { type: 'application/zip' });
                var link = document.createElement('a');
                link.href = window.URL.createObjectURL(blob);
                link.download = filename;
                document.body.appendChild(link);
                link.click();
                document.body.removeChild(link);
            }
            $("#download-all").prop("disabled", "");
            $("#download-gif").css("display", "none");
            $("#download-icon").css("display", "");
        };
        request.send();
    };

    $scope.LoadGrades = function (id) {
        $http.get("/web/homework/scores/list", {
            params: { "h": id }
        }).then(function (result) {
            $scope.feedback = result.data.item2;

            for (var i = 0; i < $scope.homework.rubrics.length; i++) {
                $scope.homework.rubrics[i].detailId = '';

                for (var j = 0; j < result.data.item1.length; j++) {
                    if ($scope.homework.rubrics[i].id == result.data.item1[j].rubricId) {
                        $scope.homework.rubrics[i].qualification = result.data.item1[j].score;
                        $scope.homework.rubrics[i].detailId = result.data.item1[j].rubricItemDetailId;
                    }
                }

                for (var j = 0; j < result.data.item1.length; j++) {
                    if ($scope.homework.rubrics[i].id == result.data.item1[j].rubricId) {
                        $scope.homework.rubrics[i].qualification = result.data.item1[j].score;
                        $scope.homework.rubrics[i].detailId = result.data.item1[j].rubricItemDetailId;
                    }
                }
            }
        });
    };

    //$scope.file = ;

    $("#file").on("change", function (e) {
        if (e.target.files.length > 0) {
            $scope.file = {
                file: e.target.files[0],
                name: e.target.files[0].name
            };
            $("#file").val(null);
            setInterval(function () { $scope.$apply(); }, 1);
        }
    });

    $scope.deleteFile = function () {
        $scope.file = undefined
    };

    $scope.loadScores = function (index) {
        $scope.studentIndex = index;
        $scope.student = $scope.listHomeworksUpLoad[$scope.studentIndex].name;
        $scope.view = 1;
        $http.get("/web/homework/GetHomeworksStudent", {
            params: { "h": $scope.listHomeworksUpLoad[$scope.studentIndex].homeworkId, "st": $scope.listHomeworksUpLoad[$scope.studentIndex].id }
        }).then(function (result) {
            $scope.homeworkStudents = result.data;
        }).catch(function () {
            $scope.homeworkStudents = [];
        });
    };

    $scope.canPreview = function (name) {
        var value = name.split(".").slice(-1).pop().toLowerCase();
        if (value == "pdf" || value == "doc" || value == "docx" || value == "ppt" || value == "pptx" || value == "xls" || value == "xlsx" || value == "png" || value == "jpg" || value == "jpeg") return true;
        return false;
    };

    $scope.preview = function (id, name, url, index) {

        $scope.fileIndex = index;

        document.getElementById("noViewer").style.display = "none";
        document.getElementById("pdfViewer").style.display = "none";
        document.getElementById("officeViewer").style.display = "none";
        document.getElementById("fileviewerImg").style.display = "none";

        if ($scope.canPreview(name)) {

            $scope.fileName = name;

            var extension = name.split('.').slice(-1)[0].toLowerCase();
            var source = `${window.location.origin}/web/homework/alumno/previsualizar/${id}`;

            if (extension == "pdf") {
                var viewer = document.getElementById("pdfViewer");
                viewer.style.display = "block";
                viewer.setAttribute("src", "");
                viewer.setAttribute("src", source);
            }
            else if (extension == "png" || extension == "jpg" || extension == "jpeg") {
                var viewer = document.getElementById("fileviewerImg");
                viewer.style.display = "block";
                viewer.setAttribute("src", `${window.location.origin}/archivos/${url}`);
            }
            else {
                var viewer = document.getElementById("officeViewer");
                viewer.style.display = "block";
                viewer.setAttribute("src", "https://view.officeapps.live.com/op/embed.aspx?src=" + `${window.location.origin}/archivos/${url}`);
            }
        }
        else {
            var viewer = document.getElementById("noViewer");
            viewer.style.display = "block";
        }
    };
});

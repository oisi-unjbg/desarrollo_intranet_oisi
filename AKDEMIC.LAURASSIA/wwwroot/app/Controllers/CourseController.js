app.controller('CourseController', function (readParameters, $scope, $http) {
    $scope.isListUser = false;
    $scope.isListGuide = false;

    $scope.activities = {
        forums: 0,
        exams: 0,
        homeworks: 0
    };

    $http.get("/web/course/actividades-pendientes", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.activities = result.data;
    }).catch(function () {
        $scope.activities = [];
    });

    $('#file').bind('change', function () {
        if (this.files.length > 0) {
            $scope.photo = this.files[0];
            $('#photo-name').text(this.files[0].name);
            $scope.url = this.files[0];
        }
        else {
            $scope.photo = null;
            $('#photo-name').text('');
        }
    });

    $scope.loadPhoto = function (data, name, photo) {
        $('#file').val(null);
        $scope.courseId = data;
        $('#course-photo').modal();
        $('#course-photo h4 span').text(name);
        if (photo === "null") {
            $('#photo-name').text('');
        }
        else {
            $('#photo-name').text('banner.jpg');
            $scope.url = `../../../../archivos/${photo}`.replaceAll('\\', '/');
            $scope.$apply();
        }
    };

    $scope.savePhoto = function () {

        if ($scope.photo == null) {
            swal({
                title: 'Alerta',
                text: 'Debe adjuntar una imagen',
                type: "info",
                showCancelButton: false,
                confirmButtonColor: "#EF5350",
                confirmButtonText: "Ok",
                closeOnConfirm: true
            });
        }
        else {
            var data = {
                photo: $scope.photo
            };

            $http({
                method: 'POST',
                url: `/web/course/imagen/${$scope.courseId}`,
                data: _app.functions.toFormData(data),
                headers: { 'Content-Type': undefined }
            }).then(function (result) {
                $('#add').modal('hide');
                _app.functions.alert('success', 'Completado', 'Imagen guardada correctamente');
                $('#course-photo').modal('hide');
                datatabe.ajax.reload();
            }).catch(function (result) {
                _app.functions.alert('error', 'Error', 'Ocurrió un error');
            }).finally(function () {
                $scope.loader(false);
            });
        }
    };

    //Lista todas las secciones para ese curso
    $scope.list = function (courseId) {
        $http.get(`/web/course/${courseId}/sections/list`, {
            params: { "termId": $("#col4_filter").val() }
        }).then(function (result) {
            if (result.data === "")
                result.data = [];
            $('#sections-list').modal();
            $('#courseName').text(result.data.courseName);
            $scope.listsections = result.data.sections;
            $scope.$apply;
        }).catch(function (result) {
            $scope.listsections = [];
        });
    };

    //Listar los anuncios de la seccion del alumno
    $http.get("/web/announcement/listbysection", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listAnnouncement = result.data;
    }).catch(function () {
        $scope.listAnnouncement = [];
    });

    //Obtener el horario de la seccion del Alumno
    $http.get("/web/schedule/listbysection", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listSchedule = result.data;
    }).catch(function () {
        $scope.listSchedule = [];
    });

    //Obtener el profesor de la seccion del Alumno
    $http.get("/web/section/list/teachersbysection", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listTeachers = result.data;
    }).catch(function () {
        $scope.listTeachers = [];
    });

    //Obtener calendario de la seccion del alumno
    $http.get("/web/calendar/listbysection", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.SectionCalendar = result.data;
    }).catch(function (result) {
    });

    //Listar los alumnos de la seccion
    $http.get("/web/student/section/list", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.ListStudent = result.data;
        setTimeout(function () {
            $("#students-datatable").DataTable({
                "searching": false,
                lengthChange: false,
                "bInfo": false,
                "pageLength": 100,
                "paging": false,
                "ordering": false,
            });
        }, 10);
    }).catch(function () {
        $scope.ListStudent = [];
    });

    $scope.ChangeisListUser = function (val) {
        $scope.isListGuide = false;
        if ($scope.isListUser === false) {
            $scope.isListUser = val;
        }
        else if ($scope.isListUser) {
            $scope.isListUser = val;
        }
        $scope.apply;
    };

    $http.get("/web/course/getcourseguides", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.courseGuides = result.data;
    }).catch(function () {
    });

    $scope.file = function (file) {
        window.open(file);
    };

    $scope.ChangeisListGuide = function (val) {
        $scope.isListUser = false;
        if ($scope.isListGuide === false) {
            $scope.isListGuide = val;
        }
        else if ($scope.isListGuide) {
            $scope.isListGuide = val;
        }
        $scope.apply;
    };

    $scope.SubmitFile = function () {
        $scope.isSubmitting = true;
        var fd = new FormData();
        var file = document.getElementById("input-file-now");
        fd.append("Image", file.files[0]);
        fd.append("SectionId", $scope.SectionId);
        $http.post("/web/UserInfo/editProfile", fd, {
            withCredentials: true,
            headers: { 'Content-Type': undefined },
            transformRequest: angular.identity
        }).then(function (result) {
            if (result.data.type === "Error") {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "error",
                    showCancelButton: false,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: "Ok",
                    closeOnConfirm: true
                });
            }
            else if (result.data.type === "Success") {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "success",
                    showCancelButton: false,
                    confirmButtonColor: "#66BB6A",
                    confirmButtonText: "Ok",
                    closeOnConfirm: true
                },
                    function (isconfirm) {
                        if (isconfirm) {
                            location.reload();
                        }
                    });
            }
            $('.dropify-clear').click();
        }).catch(function () {
        });
    };

    $scope.download = function () {
        $("#report").prop("disabled", "true");
        $("#gif").css("display", "");
        $("#icon").css("display", "none");
        var request = new XMLHttpRequest();
        request.open('GET', document.getElementById("report").getAttribute("data-url"));
        request.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded; charset=UTF-8');
        request.responseType = 'blob';
        request.onload = function () {
            if (request.status === 200) {
                var disposition = request.getResponseHeader('content-disposition');
                var matches = /"([^"]*)"/.exec(disposition);
                var filename = matches !== null && matches[1] ? matches[1] : 'Reporte de Notas.xlsx';
                var blob = new Blob([request.response], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                var link = document.createElement('a');
                link.href = window.URL.createObjectURL(blob);
                link.download = filename;
                document.body.appendChild(link);
                link.click();
                document.body.removeChild(link);
            }
            $("#report").prop("disabled", "");
            $("#gif").css("display", "none");
            $("#icon").css("display", "");
        };
        request.send();
    };

    $scope.redirect = function (link, text, title, ok, cancel) {
        if (!link.includes("evaluations")) {
            window.open(link, '_blank');
        }
    };

    $scope.syllabus = function () {
        var source = `/web/course/syllabus/${$scope.SectionId}`;
        var viewer = document.getElementById("pdfViewer");
        viewer.style.display = "block";
        viewer.setAttribute("src", "");
        viewer.setAttribute("src", source);
        $("#syllabus").modal("show");
    };

    $scope.teacherSyllabus = function () {
        $http.get(`/web/course/teacher-syllabus/${$scope.SectionId}`).then(function (result) {
            window.open(result.data, '_blank');
        }).catch(function () {
            swal({
                title: "Error",
                text: "No se han adjuntado sílabos",
                type: "error",
                confirmButtonColor: "#EF5350"
            });
        });
    };

    $scope.detail = function (student) {
        $("#student-detail").modal("show")
        $scope.info = student;
    };
});

app.controller('ListAllSchedule', function (readParameters, $scope, $http) {

    $scope.SectionId = readParameters.get("s");

    if ($scope.SectionId === '' || $scope.SectionId === null) {
        $scope.NoSection = true;
    }
    else {
        $scope.NoSection = false;
    }

    $scope.AddSchedule = function () {
        $('#DateBegin').val('');
        $('#CalendarId').val(0);
        $('#Title').val('');
        $("#example1").modal();
    };
});

app.controller('ListQualification', function (readParameters, $scope, $http) {
    $scope.SectionId = readParameters.get("s");

    $http.get("/web/Qualification/ListOtherEvaluations", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listOthers = result.data;
    }).catch(function (result) {
        $scope.listOthers = [];
    });

    $http.get("/web/Qualification/ListHomeworkQualification", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listHomeworks = result.data;
        for (var i = 0; i < $scope.listHomeworks.length; i++) {
            if ($scope.listHomeworks[i].homeworkstds.length > 0) {
                var max = -1;
                for (var j = 0; j < $scope.listHomeworks[i].homeworkstds.length; j++) {
                    if ($scope.listHomeworks[i].homeworkstds[j].score !== null) {
                        if ($scope.listHomeworks[i].homeworkstds[j].score > max) {
                            max = $scope.listHomeworks[i].homeworkstds[j].score;
                        }
                    }
                }

                if (max === -1) {
                    max = "-";
                }
                else {
                    max = max.toFixed(2);
                }

                $scope.listHomeworks[i].score = max;
            }
            else {
                $scope.listHomeworks[i].score = "-";
            }
        }
    }).catch(function () {
        $scope.listHomeworks = [];
    });

    $http.get("/web/Qualification/listForums", {
        params: { "s": $scope.SectionId, "o": true }
    }).then(function (result) {
        $scope.listForums = result.data;
    }).catch(function () {
        $scope.listForums = [];
    });

    $http.get("/web/Qualification/GetDataQuali", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listEvaluations = result.data;
    }).catch(function () {
        $scope.listEvaluations = [];
    });

    $scope.loadExamDetail = function (ExamId, title, index) {
        $scope.listEvaluations[index].clicked = true;
        $scope.examId = ExamId;
        $scope.examTitle = title;
        $http.get("/web/Qualification/ExamStudent", {
            params: { "e": ExamId }
        }).then(function (result) {
            $scope.ExamsDetail = result.data;
            $scope.listEvaluations[index].clicked = false;
            $("#scores").modal("show");
        }).catch(function (result) {
            $scope.ExamsDetail = null;
            $scope.listEvaluations[index].clicked = false;
            $("#scores").modal("show");
        });
    };

    $scope.loadHomeworkDetail = function (homeworkId, homeworkstds) {
        $scope.homeworks = homeworkstds;
        $("#rubric").modal("show");
    };
});

app.controller('ListQualificationTeacher', function (readParameters, $scope, $http) {
    $scope.SectionId = readParameters.get("s");
    $scope.notaMax = -1;
    $scope.id = '';

    $http.get("/web/qualification/select-unidades", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        if (result.data === "") {
            result.data = [];
        }
        $scope.listunits = result.data;
        $scope.$apply;
    }).catch(function (result) {
        $scope.listunits = [];
    });

    $http.get("/web/Qualification/ListAllEvaluationsProfessor", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.ListEvaluations = result.data;
    }).catch(function (result) {
        $scope.ListEvaluations = [];
    });

    $http.get("/web/homework/list", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listHomeworks = result.data;
    }).catch(function (result) {
        $scope.listHomeworks = [];
    });

    $http.get("/web/forum/list", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listForums = result.data;
    }).catch(function (result) {
        $scope.listForums = [];
    });

    $http.get("/web/Qualification/listparticipations", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listparticipations = result.data;
    }).catch(function (result) {
        $scope.listparticipations = [];
    });

    $scope.download = function () {
        $("#report").prop("disabled", "true");
        $("#gif").css("display", "");
        $("#icon").css("display", "none");
        var request = new XMLHttpRequest();
        request.open('GET', document.getElementById("report").getAttribute("data-url"));
        request.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded; charset=UTF-8');
        request.responseType = 'blob';
        request.onload = function () {
            if (request.status === 200) {
                var disposition = request.getResponseHeader('content-disposition');
                var matches = /"([^"]*)"/.exec(disposition);
                var filename = matches !== null && matches[1] ? matches[1] : 'Reporte de Notas.xlsx';
                var blob = new Blob([request.response], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                var link = document.createElement('a');
                link.href = window.URL.createObjectURL(blob);
                link.download = filename;
                document.body.appendChild(link);
                link.click();
                document.body.removeChild(link);
            }
            $("#report").prop("disabled", "");
            $("#gif").css("display", "none");
            $("#icon").css("display", "");
        };
        request.send();
    };

    $scope.editOtherQualification = function (id) {
        $.ajax({
            type: 'get',
            url: `/web/qualification/participation/detail`,
            data: {
                p: id
            },
            success: function (data) {
                $("#others-qualifications-form-edit input[name='Name']").val(data.name);
                $("#others-qualifications-form-edit select[id='unit-edit-select']").val(data.unidadId).trigger('change');;
                $("#others-qualifications-form-edit input[id='otherqualificationId']").val(data.id);
            },
            complete: function () {
                $("#edit-modal").modal('show');
            }
        });
    };

    $scope.deleteOtherQualification = function (id) {
        swal({
            title: "¿Estás seguro de eliminar este elemento",
            text: "¡No podrás recuperarlo!",
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: "Eliminar",
            cancelButtonText: "Cancelar",
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm) {
                $http.post("/web/qualification/eliminar-otra-calificacion?id=" + id, {
                    //id: id
                }).then(function (result) {
                    if (result.data.type === "Error") {
                        swal({
                            title: result.data.title,
                            text: result.data.body,
                            type: "error",
                            showCancelButton: false,
                            confirmButtonColor: "#EF5350",
                            confirmButtonText: "Ok",
                            closeOnConfirm: true
                        });
                    } else if (result.data.type === "Success") {
                        swal({
                            title: result.data.title,
                            text: result.data.body,
                            type: "success",
                            showCancelButton: false,
                            confirmButtonColor: "#66BB6A",
                            confirmButtonText: "Ok",
                            cancelButtonText: result.data.cancel,
                            closeOnConfirm: true
                        }, function () {
                            $http.get("/web/Qualification/listparticipations", {
                                params: { "s": $scope.SectionId }
                            }).then(function (result) {
                                $scope.listparticipations = result.data;
                            }).catch(function (result) {
                                $scope.listparticipations = [];
                            });
                        });
                    }
                }).catch(function (result) {
                });
            }
        })
    };

    $scope.addOtherQualification = function () {
        $('#add-modal').modal();
    };

    $("#others-qualifications-form").submit(function (e) {
        $("#add-modal button").attr("disabled", "disabled");
        e.preventDefault()
        var fd = new FormData($("#others-qualifications-form")[0]);
        fd.append("s", $scope.SectionId);

        $http({
            method: 'POST',
            url: `/web/qualification/guardar-otra-calificacion`,
            data: fd,
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            $("#add-modal").modal('hide');
            $("#others-qualifications-form")[0].reset();
            if (result.data.type === "Error") {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "error",
                    showCancelButton: false,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: "Ok",
                    closeOnConfirm: true
                }, function () {
                });
            } else if (result.data.type === "Success") {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "success",
                    showCancelButton: false,
                    confirmButtonColor: "#66BB6A",
                    confirmButtonText: "Ok",
                    cancelButtonText: result.data.cancel,
                    closeOnConfirm: true
                }, function () {
                    $http.get("/web/Qualification/listparticipations", {
                        params: { "s": $scope.SectionId }
                    }).then(function (result) {
                        $scope.listparticipations = result.data;
                    }).catch(function (result) {
                        $scope.listparticipations = [];
                    });
                });
            }
        }).catch(function (result) {
            swal({
                title: result.data.title,
                text: result.data.body,
                type: "error",
                showCancelButton: true,
                confirmButtonColor: "#EF5350",
                confirmButtonText: "Ok",
                cancelButtonText: result.data.cancel,
                closeOnConfirm: true
            });
        }).finally(function () {
            $("#add-modal button").attr("disabled", null);
        });
        return false;
    });

    $("#others-qualifications-form-edit").submit(function (e) {
        e.preventDefault()
        var fd = new FormData($("#others-qualifications-form-edit")[0]);

        $http({
            method: 'POST',
            url: `/web/qualification/editar-otra-calificacion`,
            data: fd,
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            $("#edit-modal").modal('hide');
            if (result.data.type === "Error") {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "error",
                    showCancelButton: false,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: "Ok",
                    closeOnConfirm: true
                }, function () {
                });
            } else if (result.data.type === "Success") {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "success",
                    showCancelButton: false,
                    confirmButtonColor: "#66BB6A",
                    confirmButtonText: "Ok",
                    cancelButtonText: result.data.cancel,
                    closeOnConfirm: true
                }, function () {
                    $http.get("/web/Qualification/listparticipations", {
                        params: { "s": $scope.SectionId }
                    }).then(function (result) {
                        $scope.listparticipations = result.data;
                    }).catch(function (result) {
                        $scope.listparticipations = [];
                    });
                });
            }
        }).catch(function (result) {
            swal({
                title: result.data.title,
                text: result.data.body,
                type: "error",
                showCancelButton: true,
                confirmButtonColor: "#EF5350",
                confirmButtonText: "Ok",
                cancelButtonText: result.data.cancel,
                closeOnConfirm: true
            });
        });
        return false;
    });
});

app.controller('ListQualificationDetails', function (readParameters, $scope, $http) {
    $scope.ExamId = readParameters.get("e");
    $scope.SectionId = readParameters.get("s");
    $scope.StudentId = readParameters.get("st");
    $scope.itemActive = "";
    $http.get("/web/evaluations/EvaluationDetailTeacher", {
        params: { "e": $scope.ExamId }
    }).then(function (result) {
        $scope.Evaluation = result.data;
    }).catch(function () {
        $scope.Evaluation = "";
    });

    $http.get("/web/qualification/liststudentsqualifications", {
        params: { "e": $scope.ExamId, "s": $scope.SectionId }
    }).then(function (result) {
        $scope.StudentQualification = result.data;
    }).catch(function () {
        $scope.StudentQualification = "";
    });

    $scope.validate = function (index) {
        if (isNaN($scope.StudentQualification[index].qualification))
            $scope.StudentQualification[index].qualification = 0;
        if ($scope.StudentQualification[index].qualification > 20)
            $scope.StudentQualification[index].qualification = 20;
        if ($scope.StudentQualification[index].qualification < 0)
            $scope.StudentQualification[index].qualification = 0;
        $scope.StudentQualification[index].qualification = Number($scope.StudentQualification[index].qualification).toFixed(2);
    };

    $scope.loadScores = function (user, index, e, st) {
        $scope.user = user;
        $http.get("/web/qualification/GetExamsStudent", {
            params: { "e": e, "st": st }
        }).then(function (result) {
            $scope.ExamsDetail = result.data;
            $('#scores').modal({ backdrop: 'static', keyboard: false });
            $scope.StudentQualification[index].clicked = false;
        }).catch(function () {
            $scope.ExamsDetail = "";
            $('#scores').modal({ backdrop: 'static', keyboard: false });
            $scope.StudentQualification[index].clicked = false;
        });
    };

    $scope.RestoreProductScore = function (resolutionId, Title, Message, Button, ButtonCancel) {
        swal({
            title: Title,
            text: Message,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: Button,
            cancelButtonText: ButtonCancel,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm) {
                $http.post("/web/qualification/RestoreProductScores?r=" + resolutionId, {
                    //"resolutionId": resolutionId,
                }).then(function (result) {
                    if (result.data.type === "Error") {
                        swal({
                            title: result.data.title,
                            text: result.data.body,
                            type: "error",
                            showCancelButton: false,
                            confirmButtonColor: "#EF5350",
                            confirmButtonText: "Ok",
                            closeOnConfirm: true
                        }, function () {
                            $("#scores").modal("hide");
                        });
                    } else if (result.type === "Success") {
                        swal({
                            title: result.data.title,
                            text: result.data.body,
                            type: "success",
                            showCancelButton: false,
                            confirmButtonColor: "#66BB6A",
                            confirmButtonText: "Ok",
                            cancelButtonText: result.cancel,
                            closeOnConfirm: true
                        }, function () {
                            $("#scores").modal("hide");
                            $http.get("/web/qualification/liststudentsqualifications", {
                                params: { "e": $scope.ExamId, "s": $scope.SectionId }
                            }).then(function (result) {
                                $scope.StudentQualification = result.data;
                            }).catch(function () {
                                $scope.StudentQualification = "";
                            });
                        });
                    }
                }).catch(function (result) {
                });
            }
        })
    };

    $scope.DeleteConfirmationMessage = function (resolutionId, Title, Message, Button, ButtonCancel) {
        swal({
            title: Title,
            text: Message,
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: Button,
            cancelButtonText: ButtonCancel,
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm) {
                $http.post("/web/qualification/DeleteStudentAttempt?resolutionId=" + resolutionId, {
                    //"resolutionId": resolutionId,
                }).then(function (result) {
                    if (result.data.type === "Error") {
                        swal({
                            title: result.data.title,
                            text: result.data.body,
                            type: "error",
                            showCancelButton: false,
                            confirmButtonColor: "#EF5350",
                            confirmButtonText: "Ok",
                            closeOnConfirm: true
                        }, function () {
                            $("#scores").modal("hide");
                        });
                    } else if (result.data.type === "Success") {
                        swal({
                            title: result.data.title,
                            text: result.data.body,
                            type: "success",
                            showCancelButton: false,
                            confirmButtonColor: "#66BB6A",
                            confirmButtonText: "Ok",
                            cancelButtonText: result.data.cancel,
                            closeOnConfirm: true
                        }, function () {
                            $("#scores").modal("hide");
                            $http.get("/web/qualification/liststudentsqualifications", {
                                params: { "e": $scope.ExamId, "s": $scope.SectionId }
                            }).then(function (result) {
                                $scope.StudentQualification = result.data;
                            }).catch(function () {
                                $scope.StudentQualification = "";
                            });
                        });
                    }
                }).catch(function (result) {
                });
            }
        })
    };

    $scope.Recover = function (resolutionId) {
        swal({
            title: "Se recuperará el intento del alumno",
            text: "",
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: "Aceptar",
            cancelButtonText: "Cancelar",
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm) {
                $http.post("/web/qualification/RecoverStudentAttempt?resolutionId=" + resolutionId, {
                }).then(function (result) {
                    if (result.data.type === "Error") {
                        swal({
                            title: result.data.title,
                            text: result.data.body,
                            type: "error",
                            showCancelButton: false,
                            confirmButtonColor: "#EF5350",
                            confirmButtonText: "Ok",
                            closeOnConfirm: true
                        }, function () {
                            $("#scores").modal("hide");
                        });
                    } else if (result.data.type === "Success") {
                        swal({
                            title: result.data.title,
                            text: result.data.body,
                            type: "success",
                            showCancelButton: false,
                            confirmButtonColor: "#66BB6A",
                            confirmButtonText: "Ok",
                            cancelButtonText: result.data.cancel,
                            closeOnConfirm: true
                        }, function () {
                            $("#scores").modal("hide");
                            $http.get("/web/qualification/liststudentsqualifications", {
                                params: { "e": $scope.ExamId, "s": $scope.SectionId }
                            }).then(function (result) {
                                $scope.StudentQualification = result.data;
                            }).catch(function () {
                                $scope.StudentQualification = "";
                            });
                        });
                    }
                }).catch(function (result) {
                });
            }
        })
    }
});
app.controller('RateExam', function (readParameters, $scope, $http) {
    $scope.ExamId = readParameters.get("e");
    $scope.SectionId = readParameters.get("s");
    $scope.ExamResolutionId = readParameters.get("r");

    $http.get("/web/evaluations/EvaluationDetailTeacher", {
        params: { "e": $scope.ExamId }
    }).then(function (result) {
        $scope.Evaluation = result.data;
    }).catch(function () {
        $scope.Evaluation = "";
    });

    $http.get("/web/qualification/ListQuestion", {
        params: { "r": $scope.ExamResolutionId }
    }).then(function (result) {
        $scope.student = result.data.student;
        $scope.listQuestion = result.data.questions;
    }).catch(function (result) {
        $scope.listQuestion = [];
    });

    $scope.load = function () {
        var loader = document.getElementById("loader");
        loader.style.height = loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.width = loader.parentNode.getBoundingClientRect().width + "px";
        loader.style.marginTop = "-" + loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.marginLeft = "-15px";
        loader.style.display = "block";
    };

    $scope.clear = function () {
        $(".imgInp").val('');
        $(".small").text('');
        $("#qualification").modal("hide");
        $scope.examDetail.fileVal = null;
    };

    $scope.isInvalid = function () {
        return false;
    };

    $scope.qualify = function () {

        if ($("#qualification .input-validation-error").length > 0) {
            swal({
                title: '',
                text: 'Ingrese los campos correctamente',
                type: "error",
                showCancelButton: false,
                confirmButtonColor: "#EF5350",
                confirmButtonText: "Ok",
                closeOnConfirm: false
            });
            return;
        }

        swal({
            title: '¿Está seguro que desea calificar este examen?',
            text: '',
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#66BB6A",
            confirmButtonText: 'Confirmar',
            cancelButtonText: 'Cancelar',
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm) {
                var rubrics = [];

                if ($scope.examDetail.question.rubricType == 0) {
                    for (var i = 0; i < $scope.examDetail.question.rubrics.length; i++) {
                        rubrics.push({
                            Score: $scope.examDetail.question.rubrics[i].qualification.toString().replace(".", ","),
                            VExamDetailId: $scope.examDetail.id,
                            QuestionRubricId: $scope.examDetail.question.rubrics[i].id
                        });
                    }
                }
                else {
                    for (var i = 0; i < $scope.examDetail.question.rubrics.length; i++) {
                        rubrics.push({
                            Score: $scope.examDetail.question.rubrics[i].qualification.toString().replace(".", ","),
                            VExamDetailId: $scope.examDetail.id,
                            QuestionRubricDetailId: $scope.examDetail.question.rubrics[i].detailId,
                            QuestionRubricId: $scope.examDetail.question.rubrics[i].id
                        });
                    }
                }

                var _data = {
                    "question": {
                        "QuestionId": $scope.examDetail.question.id,
                        "Feedback": $scope.feedback,
                        "AnswerOpenQlf": $scope.rubricScore().replace(".", ","),
                        "AnswerOpenQlfFile": $scope.examDetail.fileVal,
                        "Rubrics": rubrics
                    },
                    "sectionId": $scope.SectionId,
                    "r": $scope.ExamResolutionId
                }
                var fd = _app.functions.toFormData(_data);
                $http({
                    method: 'POST',
                    url: '/Web/qualification/RateExam',
                    data: fd,
                    withCredentials: true,
                    headers: { 'Content-Type': undefined },
                    transformRequest: angular.identity
                }).then(function (result) {
                    $http.get("/web/qualification/ListQuestion", {
                        params: { "r": $scope.ExamResolutionId }
                    }).then(function (result) {
                        $scope.student = result.data.student;
                        $scope.listQuestion = result.data.questions;
                    }).catch(function (result) {
                        $scope.listQuestion = [];
                    });

                    if (result.data.itsOk) {
                        swal({
                            title: result.data.title,
                            text: result.data.message,
                            type: 'success',
                            confirmButtonColor: '#66BB6A'
                        });
                    } else {
                        swal({
                            title: result.data.title,
                            text: result.data.message,
                            type: "error",
                            confirmButtonColor: "#EF5350"
                        });
                    }
                }).catch(function (result) {
                });
            }
        });
    };
    $scope.DownloadFile = function (url) {
        window.open(url);
    };

    $(".imgInp").on("change", function (e) {
        if (e.target.files.length == 0) {
            $(".small").text('');
        }
        else {
            $scope.examDetail.fileVal = e.target.files[0];
            $(".small").text(e.target.files[0].name);
        }
        setInterval(function () { $scope.$apply(); }, 2);
    });

    $scope.canPreview = function (name) {
        if (name == null) return false;

        var value = name.split(".").slice(-1).pop().toLowerCase();
        if (value == "pdf" || value == "doc" || value == "docx" || value == "ppt" || value == "pptx" || value == "xls" || value == "xlsx" || value == "png" || value == "jpg" || value == "jpeg") return true;
        return false;
    };

    $scope.preview = function (url) {
        document.getElementById("noViewer").style.display = "none";
        document.getElementById("pdfViewer").style.display = "none";
        document.getElementById("officeViewer").style.display = "none";
        document.getElementById("fileviewerImg").style.display = "none";

        if (url == null || url == "") return;

        if ($scope.canPreview(url)) {
            var extension = url.split('.').slice(-1)[0].toLowerCase();

            if (extension == "pdf") {
                var viewer = document.getElementById("pdfViewer");
                viewer.style.display = "block";
                viewer.setAttribute("src", "");
                viewer.setAttribute("src", `${window.location.origin}${url}`);
            }
            else if (extension == "png" || extension == "jpg" || extension == "jpeg") {
                var viewer = document.getElementById("fileviewerImg");
                viewer.style.display = "block";
                viewer.setAttribute("src", `${window.location.origin}${url}`);
            }
            else {
                var viewer = document.getElementById("officeViewer");
                viewer.style.display = "block";
                viewer.setAttribute("src", "https://view.officeapps.live.com/op/embed.aspx?src=" + `${window.location.origin}${url}`);
            }
        }
        else {
            var viewer = document.getElementById("noViewer");
            viewer.style.display = "block";
            $("#noViewer a")[0].setAttribute("href", `${window.location.origin}${url}`);
        }
    };

    $scope.select = function (item, index) {
        $scope.index = index;
        $scope.examDetail = item;
        if (item.question.elements[0] != null)
            $scope.preview(item.question.elements[0].option);
        $('#qualification').modal({ backdrop: 'static', keyboard: false });
    };

    $scope.rubricScore = function () {
        var score = 0;
        if ($scope.examDetail != undefined) {
            for (var i = 0; i < $scope.examDetail.question.rubrics.length; i++) {
                if ($scope.examDetail.question.rubrics[i].qualification != undefined) {
                    score += $scope.examDetail.question.rubrics[i].qualification;
                }
            }
        }
        return score.toString().replace(".", ",");
    };
});
app.controller('ListUnits', function (readParameters, $scope, $http) {
    $scope.SectionId = readParameters.get("s");
    $scope.GetPath = function (Id, UnitId) {
        $http.get("/web/Unit/GetUrlPathUnit", {
            params: { "UnitChildId": Id, "UnitId": UnitId }
        }).then(function (result) {
            $scope.PDFPath = result.data;
            PDFObject.embed($scope.PDFPath, "#pdfview");
        }).catch(function () {
        });
    };
});
app.controller('ListUnitsPro', function (readParameters, $scope, $http) {
    $scope.SectionId = readParameters.get("s");
    $('#nestable3').change(function () {
        json = $('.dd').nestable('serialize');
        $http.post("/web/Unit/SaveUnits", JSON.stringify(json)).then(function () {
        }).catch(function () {
        });
    });
});
app.controller('ClassroomController', function (readParameters, $scope, $http) {
    $scope.SectionId = readParameters.get("s");
    $scope.show_table = true;
    $http.get("/Classroom/listClassroom", {
        params: { "SectionId": $scope.SectionId }
    }).then(function (result) {
        $scope.ListClasses = result.data;
    }).catch(function () {
    });

    $scope.getUsage = function (classId) {
        $http.get("/Classroom/usage", {
            params: { "ClassId": classId }
        }).then(function (result) {
            $scope.listClassroom = result.data.usage;
            $scope.virtualclass = result.data.virtualclass;
            $scope.show_table = false;
        }).catch(function (result) {
        });
    };

    $scope.ShowTable = function (value) {
        $scope.show_table = value;
    };
});

app.controller('ListForumQualification', function (readParameters, $scope, $http) {
    $scope.ForumId = readParameters.get("f");
    $scope.SectionId = readParameters.get("s");
    $scope.itemActive = "";
    $http.get("/web/forum/detail", {
        params: { "f": $scope.ForumId }
    }).then(function (result) {
        $scope.Forum = result.data;
    }).catch(function () {
        $scope.Forum = "";
    });

    $http.get("/web/qualification/ListForumQualification", {
        params: { "f": $scope.ForumId, "s": $scope.SectionId }
    }).then(function (result) {
        $scope.StudentQualification = result.data;
    }).catch(function () {
        $scope.StudentQualification = [];
    });
});
app.controller('ListParticipationQualification', function (readParameters, $scope, $http) {
    $scope.ParticipationId = readParameters.get("p");
    $scope.SectionId = readParameters.get("s");
    $scope.itemActive = "";
    $http.get("/web/qualification/participation/detail", {
        params: { "p": $scope.ParticipationId }
    }).then(function (result) {
        $scope.Participation = result.data;
    }).catch(function () {
        $scope.Participation = "";
    });

    $http.get("/web/qualification/ListParticipationStudents", {
        params: { "p": $scope.ParticipationId }
    }).then(function (result) {
        $scope.StudentQualification = result.data;
    }).catch(function () {
        $scope.StudentQualification = [];
    });

    $scope.verify = function (index) {
        var found = $scope.StudentQualification[index];
        var max = 20;
        var value = Number(found.score.replace(',', '.'));
        if (isNaN(value))
            value = 0;
        if (value > max)
            value = max;
        if (value < 0)
            value = 0;
        value = value.toFixed(2);
        found.score = value;
        $("#Score-" + index).val(value);
        $scope.apply;
    };

    $scope.load = function () {
        var loader = document.getElementById("loader");
        loader.style.height = loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.width = loader.parentNode.getBoundingClientRect().width + "px";
        loader.style.marginTop = "-" + loader.parentNode.getBoundingClientRect().height + "px";
        loader.style.marginLeft = "-15px";
        loader.style.display = "block";
    };

    $scope.SaveGradesParticipations = function () {
        var data = [];
        $scope.StudentQualification.forEach(function (item) {
            var obj = {
                "UserId": item.userId,
                "Score": item.score.toString().replace(',', '.'),
                "StudentSectionId": item.id,
            };
            data.push(obj);
        });
        var _data = {
            "questionScore": data,
            "participationId": $scope.ParticipationId,
        }
        var fd = _app.functions.toFormData(_data);

        $http({
            method: 'POST',
            url: '/Web/qualification/guardar-participacion',
            data: fd,
            withCredentials: true,
            headers: { 'Content-Type': undefined },
            transformRequest: angular.identity
        }).then(function (result) {
            if (result.data.itsOk) {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: 'success',
                    confirmButtonColor: '#66BB6A'
                }, function (isconfirm) {
                    if (isconfirm) {
                        window.location.reload();
                    }
                });
            } else {
                swal({
                    title: result.data.title,
                    text: result.data.message,
                    type: "error",
                    confirmButtonColor: "#EF5350"
                }, function (isconfirm) {
                    if (isconfirm) {
                    }
                });
            }
        }).catch(function (result) {
        });
    };
});
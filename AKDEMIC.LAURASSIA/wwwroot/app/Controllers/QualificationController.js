app.controller('evaluation', function (readParameters, $scope, $http) {
    $scope.calificationId = "";
    $scope.approbedMinimum = -1;
    $scope.calificationPoints = -1;

    $http.get("/web/qualification/get").then(function (result) {
        $scope.calificationId = result.datacalificationId;
        $scope.approbedMinimum = result.data.approbedMinimum;
        $scope.calificationPoints = result.data.calificationPoints;
    }).catch(function (result) {
    });

    $scope.Update = function () {
        $http.post("/web/qualification/update", {
            "calificationId": $scope.calificationId,
            "approbedMinimum": document.getElementById("approbedMinimum").value,
            "calificationPoints": document.getElementById("calificationPoints").value
        }).then(function (result) {
            swal({
                title: result.data.message,
                text: result.data.title,
                type: "success",
                showCancelButton: false,
                confirmButtonColor: "#66BB6A",
                confirmButtonText: "Ok",
                cancelButtonText: "",
                closeOnConfirm: false
            }, function (confirmation) {
                window.location.href = "/web/qualification/manage/qualification";
                location.reload();
            });
        }).catch(function (result) {
            swal({
                title: result.data.message,
                text: result.data.title,
                type: "success",
                showCancelButton: false,
                confirmButtonColor: "#66BB6A",
                confirmButtonText: "Ok",
                cancelButtonText: "",
                closeOnConfirm: false
            }, function (confirmation) {
                window.location.href = "/web/qualification/manage/qualification";
            });
        });
    };

    $scope.validate = function () {
        var min = Number(document.getElementById("approbedMinimum").value);
        var max = Number(document.getElementById("calificationPoints").value);
        if (min < 0)
            min = 11;
        if (max < 0)
            max = 20;
        if (min > max)
            min = max;
        if (max < min)
            max = min;
        document.getElementById("approbedMinimum").value = min.toString();
        document.getElementById("calificationPoints").value = max.toString();
    }
});

app.controller('publishGrade', function (readParameters, $scope, $http) {
    $scope.SectionId = readParameters.get("s");
    $scope.CourseUnitId = readParameters.get("c");
    $scope.EvaluationId = readParameters.get("e");
    $scope.stated = '1'
    $scope.dataCompleted = false;
    $scope.loader = false;
    $scope.btnPublishDisabled = false;
    $scope.btnPrevisualizationDisabled = false;
    $scope.listHomeworks = [];
    $scope.ListEvaluations = [];
    $scope.listForums = [];
    $scope.listGradeConfigurations = [];
    $scope.listPrevisualization = [];
    var options = {
        dom: 'lrtip',
        language: {
            "sLengthMenu": "Mostrar _MENU_ registros",
            "sZeroRecords": "No se encontraron resultados",
            "sEmptyTable": "Ningún dato disponible en esta tabla",
            "sInfo": "Mostrando _START_ - _END_ de _TOTAL_ registros",
            "sInfoEmpty": "Mostrando 0 - 0 de 0 registros",
            "sInfoFiltered": "(filtrado de _MAX_ registros)",
            "sInfoPostFix": "",
            "sSearch": "Buscar:",
            "sDom": 'lrtip',
            "sUrl": "",
            "sInfoThousands": ",",
            "sLoadingRecords": "Cargando...",
            "oPaginate": {
                "sFirst": "Primero",
                "sLast": "Último",
                "sNext": "Siguiente",
                "sPrevious": "Anterior"
            }
        },
        lengthMenu: [10, 25, 50],
        pagingType: "full_numbers",
        sPaginationType: "full_numbers",
        ordering: false,
        responsive: true,
        paging: true,
        processing: true,
        serverSide: true,
        "bProcessing": true,
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/web/qualification/get-units?s=${$scope.SectionId}`
        },
        columns: [
            { data: "evaluationName", title: "Evaluación" },
            { data: "evaluationPercentage", title: "Peso" },
            {
                data: null,
                title: "Opciones",
                render: function (data, type, row, meta) {
                    if (data.hasGrades) {
                        return '<span>Calificado</span>';
                    } else {
                        return `<a href="/web/qualification/publish-grade-configuration?e=${data.id}&&s=${$scope.SectionId}&&c=${data.courseUnitId}" class="btn btn-back btn-sm">Gestionar</a>`;
                    }

                }
            }
        ],
        rowGroup: {
            dataSrc: "group.name"
        }
    };

    var datatable = $("#tbl-data").DataTable(options);
    $scope.selectedFunction = function (value) {
        $scope.stated = value;
    };

    function truncateString(str, num) {
        if (str.length > num) {
            return str.slice(0, num) + "...";
        }
        else {
            return str;
        }
    };

    $scope.addGradeConfiguration = function (activityId, name, date, type) {
        swal({
            title: "Confirmación",
            text: "¿Está seguro que desea agregar evaluación?",
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: "Sí",
            cancelButtonText: "Cancelar",
            closeOnConfirm: false,
        }, function () {
            if ($scope.listGradeConfigurations.find(x => x.activityId === activityId)) {
                swal({
                    title: "",
                    text: "El registro ya fue agregado",
                    type: "warning",
                    confirmButtonColor: "#DD6B55",
                    confirmButtonText: "Ok"
                });
                return false;
            } else {
                $scope.listGradeConfigurations.push({ "activityId": activityId, "name": truncateString(name, 52), "date": date, "type": type, "percent": 0 });

                if (type == '1') {
                    var found = $scope.ListEvaluations.find(x => x.evaluationId === activityId);
                    found.selected = true;
                }
                if (type == '2') {
                    var found = $scope.listForums.find(x => x.forumId === activityId);
                    found.selected = true;
                }
                if (type == '3') {
                    var found = $scope.listOthers.find(x => x.id === activityId);
                    found.selected = true;
                }
                if (type == '4') {
                    var found = $scope.listHomeworks.find(x => x.id === activityId);
                    found.selected = true;
                }

                setInterval(function () { $scope.$apply(); }, 1);
                swal({
                    title: "",
                    text: "Agregado con éxito",
                    type: "success",
                    confirmButtonColor: "#66BB6A",
                    confirmButtonText: "Ok"
                });
            }
            $scope.listPrevisualization = [];
            $scope.dataCompleted = false;
            $scope.loader = false;
            $scope.btnPrevisualizationDisabled = false;
            setInterval(function () { $scope.$apply(); }, 1);
        });
    };

    $scope.deleteGradeConfiguration = function (activityId, type) {
        var index = $scope.listGradeConfigurations.findIndex(v => v.activityId === activityId);

        $scope.listGradeConfigurations.splice(index, 1);
        if (type == '1') {
            var found = $scope.ListEvaluations.find(x => x.evaluationId === activityId);
            found.selected = false;
        }
        if (type == '2') {
            var found = $scope.listForums.find(x => x.forumId === activityId);
            found.selected = false;
        }
        if (type == '3') {
            var found = $scope.listOthers.find(x => x.id === activityId);
            found.selected = false;
        }
        if (type == '4') {
            var found = $scope.listHomeworks.find(x => x.id === activityId);
            found.selected = false;
        }

        $scope.listPrevisualization = [];
        $scope.dataCompleted = false;
        $scope.loader = false;
        $scope.btnPrevisualizationDisabled = false;
        setInterval(function () { $scope.$apply(); }, 1);
    };

    $scope.changePercent = function (activityId, $element) {
        var index = $scope.listGradeConfigurations.findIndex(v => v.activityId === activityId);
        $scope.listGradeConfigurations[index].percent = $element.currentTarget.value;
    };

    $scope.Previsualization = function () {
        $scope.btnPrevisualizationDisabled = false;
        if ($scope.listGradeConfigurations.length == 0) {
            swal({
                title: "",
                text: "Primero debe agregar registros",
                type: "warning",
                confirmButtonColor: "#DD6B55",
                confirmButtonText: "Ok"
            });
            $scope.btnPrevisualizationDisabled = false;
            return false;
        } else {
            var total = 0
            for (var i = 0, _len = $scope.listGradeConfigurations.length; i < _len; i++) {
                total += parseInt($scope.listGradeConfigurations[i].percent)
            }
            if (total != 100) {
                swal({
                    title: "",
                    text: "Para poder previsualizar las notas la suma total de los porcentajes debe que ser del 100%",
                    type: "warning",
                    confirmButtonColor: "#DD6B55",
                    confirmButtonText: "Ok"
                });
                $scope.btnPrevisualizationDisabled = false;
                return false;
            } else {
                $scope.dataCompleted = false;
                $scope.btnPrevisualizationDisabled = true;
                $scope.btnPublishDisabled = true;
                $scope.loader = true;
                $scope.listPrevisualization = [];
                setInterval(function () { $scope.$apply(); }, 1);

                var _data = {
                    "data": $scope.listGradeConfigurations,
                    "s": $scope.SectionId
                }
                var fd = _app.functions.toFormData(_data);

                $http({
                    method: 'POST',
                    url: '/web/qualification/previsualization',
                    data: fd,
                    withCredentials: true,
                    headers: { 'Content-Type': undefined },
                    transformRequest: angular.identity
                }).then(function (result) {
                    $scope.listPrevisualization = result.data;
                    $scope.dataCompleted = true;
                    $scope.btnPublishDisabled = false;
                    $scope.btnPrevisualizationDisabled = true;
                    setInterval(function () { $scope.$apply(); }, 1);
                });
            }
        }
    };

    $scope.PublishResults = function () {
        if ($scope.listPrevisualization.length == 0) {
            swal({
                title: "",
                text: "No se puede publicar las evaluaciones sin previasulización",
                type: "warning",
                confirmButtonColor: "#DD6B55",
                confirmButtonText: "Ok"
            });
            return false;
        } else {
            var list = [];
            for (var i = 0; i < $scope.listPrevisualization.length; i++) {
                list.push({
                    studentSectionId: $scope.listPrevisualization[i].studentSectionId,
                    score: $scope.listPrevisualization[i].score.toString().replace(".", ",")
                });
            }

            var _data = {
                "data": list,
                "s": $scope.SectionId,
                "EvaluationId": $scope.EvaluationId
            }
            var fd = _app.functions.toFormData(_data);

            $http({
                method: 'POST',
                url: '/web/qualification/publish-grades',
                data: fd,
                withCredentials: true,
                headers: { 'Content-Type': undefined },
                transformRequest: angular.identity
            }).then(function (result) {
                swal({
                    title: "",
                    text: "Se publicaron las notas correctamente",
                    type: "success",
                    confirmButtonColor: "#66BB6A",
                    confirmButtonText: "Ok"
                });
            }).catch(function (error) {
                swal({
                    title: "",
                    text: error,
                    type: "error",
                    confirmButtonColor: "#DD6B55",
                    confirmButtonText: "Ok"
                });
            });
        }
    };

    $scope.ViewDetails = function (acumulativeScore) {
        swal({
            title: "Detalle de la nota final",
            text: acumulativeScore,
            type: "success",
            confirmButtonColor: "#66BB6A",
            confirmButtonText: "Ok"
        });
    };

    $scope.samePercent = function () {
        if ($scope.listGradeConfigurations.length == 1)
            $scope.listGradeConfigurations[0].percent = 100;
        else {
            var partial = Math.floor(100 / $scope.listGradeConfigurations.length);
            var sum = 0;
            for (var i = 0; i < $scope.listGradeConfigurations.length; i++) {
                $scope.listGradeConfigurations[i].percent = partial;

                if (i == $scope.listGradeConfigurations.length - 1) {
                    $scope.listGradeConfigurations[i].percent = 100 - sum;
                }
                sum += partial;
            }
        }
    };

    $http.get("/web/Qualification/obtener-evaluaciones-calificar", {
        params: { "s": $scope.SectionId, "c": $scope.CourseUnitId }
    }).then(function (result) {
        $scope.ListEvaluations = result.data;
        $scope.ListEvaluations.forEach(function (item) {
            if (!item.isEnded) {
                item.selected = false;
            } else {
                item.selected = true;
            }
        });
    }).catch(function (result) {
        $scope.ListEvaluations = [];
    });

    $http.get("/web/Qualification/obtener-tareas-calificar", {
        params: { "s": $scope.SectionId, "c": $scope.CourseUnitId }
    }).then(function (result) {
        $scope.listHomeworks = result.data;
        $scope.listHomeworks.forEach(function (item) {
            if (!item.isEnded) {
                item.selected = false;
            } else {
                item.selected = true;
            }
        });
    }).catch(function (result) {
        $scope.listHomeworks = [];
    });

    $http.get("/web/Qualification/obtener-foros-calificar", {
        params: { "s": $scope.SectionId, "c": $scope.CourseUnitId }
    }).then(function (result) {
        $scope.listForums = result.data;
        $scope.listForums.forEach(function (item) {
            if (!item.isEnded) {
                item.selected = false;
            } else {
                item.selected = true;
            }
        });
    }).catch(function (result) {
        $scope.listForums = [];
    });

    $http.get("/web/Qualification/listparticipations", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listOthers = result.data;
        $scope.listOthers.forEach(function (item) {
            item.selected = false;
        });
    }).catch(function (result) {
        $scope.listOthers = [];
    });
});


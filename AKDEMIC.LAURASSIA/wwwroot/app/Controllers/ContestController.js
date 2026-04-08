app.controller('index', function (readParameters, $scope, $http) {

    $scope.datatable;
    $scope.id = "#data";

    $scope.options = {
        language: lang,
        sPaginationType: "full_numbers",
        ordering: false,
        responsive: true,
        paging: true,
        processing: true,
        bFilter: false,
        serverSide: true,
        "bProcessing": true,
        ajax: {
            url: `/web/contest/list`
        },
        columns: [
            { data: "name" },
            { data: "start" },
            { data: "end" },
            { data: "publish" },
            { data: "requirements" },
            {
                data: null,
                className: 'flex',
                render: function (data, type, row, meta) {
                    return `<button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only winners"><i class="icmn-trophy"></i></button>
                            <button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only requirement"><i class="fa fa-bars"></i></button> 
                            <button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only edit">       <i class="fa fa-edit"></i></button> 
                            <button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only delete">    <i class="fa fa-trash"></i></button>`
                }
            }
        ]
    };

    $scope.get = function (id) {

        $http.get(`/web/contest/get/${id}`).then(function (result) {
            $scope.form.id = result.data.id;
            $scope.form.end = result.data.end;
            $scope.form.name = result.data.name;
            $scope.form.start = result.data.start;
            $scope.form.publish = result.data.publish;
            $scope.form.description = result.data.description;
            $scope.form.URL = '';
            $scope.invalid = false;

            $("#dateFinish").val(result.data.publish);
            $("#dateEnd").val(result.data.end);
            $("#dateBegin").val(result.data.start);

            $("#blah").html('foto.jpg');
            $('#URL').val(null);
            $("#Description").summernote("code", result.data.description);

            $('#add').modal("show");

        }).catch(function () {
            _app.functions.alert('error', 'Error', 'Ocurrió un error.');
        });
    };

    $scope.delete = function (id) {
        swal({
            title: '¿Está seguro que desea eliminar el concurso?',
            text: 'No podrá ser recuperado',
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: 'Eliminar',
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm) {
                $http({
                    method: 'POST',
                    url: `/web/contest/eliminar/${id}`,
                    data: _app.functions.toFormData($scope.form),
                    headers: { 'Content-Type': undefined }
                }).then(function (result) {
                    $scope.load();
                    _app.functions.alert('success', 'Completado', 'El concurso fue eliminado.');
                }).catch(function (result) {
                    _app.functions.alert('error', 'Error', 'Ocurrió un error.');
                }).finally(function () {
                });
            }
        });
    };

    $scope.requeriments = function (id) {
        location.href = `${location.href}/requisitos/${id}`;
    };

    $scope.winners = function (id) {
        location.href = `${location.href}/premios/${id}`;
    };


    $scope.load = function () {

        if ($scope.datatable !== undefined) {
            $scope.datatable.clear().destroy();
        }

        $scope.datatable = $($scope.id).DataTable($scope.options);

        $($scope.id).on('click', '.edit', function () {
            var id = $(this).data("id");
            $scope.get(id);
        });

        $($scope.id).on('click', '.delete', function () {
            var id = $(this).data("id");
            $scope.delete(id);
        });

        $($scope.id).on('click', '.requirement', function () {
            var id = $(this).data("id");
            $scope.requeriments(id);
        });

        $($scope.id).on('click', '.winners', function () {
            var id = $(this).data("id");
            $scope.winners(id);
        });
    };

    //datetimepicker
    (function ($) {
        $('.datepicker').datetimepicker(_app.constants.datetimepicker);
        $('.datepicker').click(function () {
            var input = $('.datepicker');
            input.trigger('input');
            input.trigger('change');
        });

        $("#dateBegin").on("dp.change", function (e) {
            $('#dateEnd').data("DateTimePicker").minDate(e.date);
            $('#dateFinish').data("DateTimePicker").minDate(e.date);
            if ($(e.target).val() === '') {
                $("#dateBegin").val(e.oldDate._i);
                $('#dateBegin').datetimepicker('hide');
            }
            else {
                $scope.form.start = $(e.target).val();
                $scope.$apply();
                $scope.validate();
            }
            $scope.$apply();
        });

        $("#dateEnd").on("dp.change", function (e) {
            $('#dateBegin').data("DateTimePicker").maxDate(e.date);
            $('#dateFinish').data("DateTimePicker").minDate(e.date);


            if ($(e.target).val() === '') {
                $("#dateEnd").val(e.oldDate._i);
                $('#dateEnd').datetimepicker('hide');
            }
            else {
                $scope.form.end = $(e.target).val();
                $scope.$apply();
                $scope.validate();
            }
            $scope.$apply();
        });

        $("#dateFinish").on("dp.change", function (e) {
            $('#dateBegin').data("DateTimePicker").maxDate(e.date);
            $('#dateEnd').data("DateTimePicker").maxDate(e.date);
            if ($(e.target).val() === '') {
                $("#dateFinish").val(e.oldDate._i);
                $('#dateFinish').datetimepicker('hide');
            }
            else {
                $scope.form.publish = $(e.target).val();
                $scope.$apply();
                $scope.validate();
            }
            $scope.$apply();
        });
    })(jQuery);

    $('#URL').bind('change', function () {
        if (this.files.length > 0) {
            if (this.files[0].size / 1000000 > 20) {
                $("#URL").val("");
                $('#blah').html("");
                swal({
                    title: $(this).data('title'),
                    text: $(this).data('subtitle'),
                    type: "warning",
                    showCancelButton: false,
                    confirmButtonColor: "#DD6B55",
                    confirmButtonText: $(this).data('answer'),
                    closeOnConfirm: false,
                    showLoaderOnConfirm: true
                });
            }
            else {
                $scope.form.URL = this.files[0];
                $('#blah').html($("#URL").val());
            }
            $scope.validate();
            $scope.$apply();
        }
    });

    $('#Description').on("summernote.change", function (e) {
        $scope.form.description = $("#Description").val();
        $scope.validate();
        setInterval(function () { $scope.$apply(); }, 1);
    });

    $('#add').on('hidden.bs.modal', function () {
        $scope.form.end = '';
        $scope.form.name = '';
        $scope.form.start = '';
        $scope.form.publish = '';
        $scope.form.description = '';
        $scope.form.URL = null;
        $scope.invalid = true;
        $("#Description").val('');
        $("#blah").html('');
        $('#URL').val(null);
        $("#Description").summernote("code", "");
        $scope.$apply();
    });

    $scope.validate = function () {
        $scope.invalid = false;
        if ($scope.form.name === undefined || $scope.form.name.length === 0)
            $scope.invalid = true;
        if ($scope.form.description === undefined || $scope.form.description.length === 0)
            $scope.invalid = true;
        if ($scope.form.start === undefined || $scope.form.start.length === 0)
            $scope.invalid = true;
        if ($scope.form.end === undefined || $scope.form.end.length === 0)
            $scope.invalid = true;
        if ($scope.form.publish === undefined || $scope.form.publish.length === 0)
            $scope.invalid = true;
        if ($("#URL").val() === "" && $scope.form.id === '')
            $scope.invalid = true;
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
        $scope.loader(true);
        $http({
            method: 'POST',
            url: '/web/contest/agregar',
            data: _app.functions.toFormData($scope.form),
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            $('#add').modal('hide');
            $scope.load();
            _app.functions.alert('success', 'Completado', 'Encuesta agregada correctamente.');
        }).catch(function (result) {
            _app.functions.alert('error', 'Error', 'Ocurrió un error.');
        }).finally(function () {
            $scope.loader(false);
        });
    };

    $scope.init = function () {
        $scope.list = [];
        $scope.load();
        $scope.form = {
            id: '',
            end: '',
            name: '',
            start: '',
            publish: '',
            description: '',
            URL: null
        };

        $scope.invalid = true;
    };

    $scope.init();
});

app.controller('requirements', function (readParameters, $scope, $http) {

    $scope.contestId = location.pathname.split("/")[4];

    $http.get(`/web/contest/get/${$scope.contestId}`).then(function (result) {
        $scope.contestName = result.data.name;
    }).catch(function () {
    });

    $scope.datatable;
    $scope.id = "#data";

    $scope.options = {
        language: lang,
        sPaginationType: "full_numbers",
        ordering: false,
        responsive: true,
        paging: true,
        processing: true,
        bFilter: false,
        serverSide: true,
        "bProcessing": true,
        ajax: {
            url: `/web/contest/requisitos/list/${$scope.contestId}`
        },
        columns: [
            { data: "name" },
            {
                data: null,
                className: 'flex',
                render: function (data, type, row, meta) {
                    return `<button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only edit">       <i class="fa fa-edit"></i></button> 
                            <button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only delete">    <i class="fa fa-trash"></i></button>
                            <button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only download">    <i class="fa fa-download"></i></button>`
                }
            }
        ]
    };

    $scope.get = function (id) {

        $http.get(`/web/contest/requisitos/get/${id}`).then(function (result) {
            $scope.form.id = result.data.id;
            $scope.form.name = result.data.name;
            $scope.form.description = result.data.description;
            $scope.form.URL = '';
            $scope.invalid = false;

            $("#Description").summernote("code", result.data.description);

            $('#add').modal("show");

        }).catch(function () {
            _app.functions.alert('error', 'Error', 'Ocurrió un error.');
        });
    };

    $scope.download = function (id) {

        location.href = `${location.origin}/web/contest/requisito/descargar/${id}`;
    };

    $scope.load = function () {

        if ($scope.datatable !== undefined) {
            $scope.datatable.clear().destroy();
        }

        $scope.datatable = $($scope.id).DataTable($scope.options);

        $($scope.id).on('click', '.edit', function () {
            var id = $(this).data("id");
            $scope.get(id);
        });

        $($scope.id).on('click', '.delete', function () {
            var id = $(this).data("id");
            $scope.delete(id);
        });

        $($scope.id).on('click', '.download', function () {
            var id = $(this).data("id");
            $scope.download(id);
        });
    };

    $scope.delete = function (id) {
        swal({
            title: '¿Está seguro que desea eliminar el requerimiento?',
            text: 'No podrá ser recuperado',
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: 'Eliminar',
            closeOnConfirm: false,
            showLoaderOnConfirm: true
        }, function (isconfirm) {
            if (isconfirm) {
                $http({
                    method: 'POST',
                    url: `/web/contest/requisitos/eliminar/${id}`,
                    data: _app.functions.toFormData($scope.form),
                    headers: { 'Content-Type': undefined }
                }).then(function (result) {
                    $scope.load();
                    _app.functions.alert('success', 'Completado', 'El requerimiento fue eliminado.');
                }).catch(function (result) {
                    _app.functions.alert('error', 'Error', 'Hay data relacionada.');
                }).finally(function () {
                });
            }
        });
    };

    $('#URL').bind('change', function () {
        if (this.files.length > 0) {
            if (this.files[0].size / 1000000 > 20) {
                $("#URL").val("");
                $('#blah').html("");
                swal({
                    title: $(this).data('title'),
                    text: $(this).data('subtitle'),
                    type: "warning",
                    showCancelButton: false,
                    confirmButtonColor: "#DD6B55",
                    confirmButtonText: $(this).data('answer'),
                    closeOnConfirm: false,
                    showLoaderOnConfirm: true
                });
            }
            else {
                $scope.form.URL = this.files[0];
                $('#blah').html($("#URL").val());
            }
            $scope.$apply();
        }
    });

    $('#Description').on("summernote.change", function (e) {
        $scope.form.description = $("#Description").val();
        $scope.validate();
        setInterval(function () { $scope.$apply(); }, 1);
    });

    $('#add').on('hidden.bs.modal', function () {
        $scope.form.name = '';
        $scope.form.description = '';
        $scope.form.URL = null;
        $scope.invalid = true;
        $("#Description").val('');
        $("#blah").html('');
        $('#URL').val(null);
        $("#Description").summernote("code", "");
        $scope.$apply();
    });

    $scope.validate = function () {
        $scope.invalid = false;
        if ($scope.form.name === undefined || $scope.form.name.length === 0)
            $scope.invalid = true;
        if ($scope.form.description === undefined || $scope.form.description.length === 0)
            $scope.invalid = true;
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
        $scope.loader(true);
        $http({
            method: 'POST',
            url: '/web/contest/requisitos/agregar',
            data: _app.functions.toFormData($scope.form),
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            $('#add').modal('hide');
            $scope.load();
            _app.functions.alert('success', 'Completado', 'Encuesta agregada correctamente.');
        }).catch(function (result) {
            _app.functions.alert('error', 'Error', 'Ocurrió un error.');
        }).finally(function () {
            $scope.loader(false);
        });
    };

    $scope.init = function () {
        $scope.list = [];
        $scope.load();
        $scope.form = {
            id: '',
            name: '',
            description: '',
            URL: null,
            contestId: $scope.contestId
        };

        $scope.invalid = true;
    };

    $scope.init();
});

app.controller('winners', function (readParameters, $scope, $http) {

    $scope.contestId = location.pathname.split("/")[4];

    $http.get(`/web/contest/get/${$scope.contestId}`).then(function (result) {
        $scope.contestName = result.data.name;
    }).catch(function () {
    });

    $http.get(`/web/contest/postulantes/${$scope.contestId}`).then(function (result) {
        $scope.students = result.data;
    }).catch(function () {
        $scope.students = [];
    });

    $scope.download = function (id) {

        location.href = `${location.href}/requisito/descargar/${id}`;
    };

    $scope.load = function () {
        $http.get(`/web/contest/postulantes/${$scope.contestId}`).then(function (result) {
            $scope.students = result.data;
        }).catch(function () {
            $scope.students = [];
        });
    };

    $scope.loader = function (status) {
        $("#data input").attr("disabled", status);
        $("#data textarea").attr("disabled", status);
    };

    $scope.submit = function (index) {

        var contestStudent = $scope.students[index];

        $scope.loader(true);
        $http({
            method: 'POST',
            url: '/web/contest/postulante/actualizar',
            data: _app.functions.toFormData(contestStudent),
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            $('#add').modal('hide');
            $scope.load();
            _app.functions.alert('success', 'Completado', 'Postulación actualizada.');
        }).catch(function (result) {
            _app.functions.alert('error', 'Error', result);
        }).finally(function () {
            $scope.loader(false);
        });
    };
});

app.controller('availableContests', function (readParameters, $scope, $http) {

    $scope.load = function () {

        $scope.skip = 0;

        $http.get(`/web/contest/concursos-disponibles/list`, {
            params: { "skip": $scope.skip }
        }).then(function (result) {
            $scope.contests = result.data.data;
            $scope.total = result.data.total;
        }).catch(function () {
            $scope.contests = [];
            $scope.total = 0;
        });

        $scope.skip2 = 0;

        $http.get(`/web/contest/concursos-finalizados/list`, {
            params: { "skip": $scope.skip2 }
        }).then(function (result) {
            $scope.contests2 = result.data.data;
            $scope.total2 = result.data.total;
        }).catch(function () {
            $scope.contests2 = [];
            $scope.total2 = 0;
        });
    };

    $scope.load();

    $scope.loadForm = function (contest) {
        $scope.contest = {};
        $("#contest-detail").modal("show");
        $("#contest-detail input").attr("value", null);
        $scope.contest = contest;
        for (var i = 0; i < $scope.contest.requirements.length; i++) {
            $scope.contest.requirements[i].studentFileName = "";
            $scope.contest.requirements[i].studentFile = null;
        }

        setInterval(function () {
            $scope.$apply();

            $('.requirement-file').bind('change', function () {

                var index = this.id.split("-")[1];

                if (this.files.length > 0) {
                    if (this.files[0].size / 1000000 > 20) {
                        $scope.contest.requirements[index].studentFileName = "";
                        $scope.contest.requirements[index].studentFile = null;
                        swal({
                            title: $(this).data('title'),
                            text: $(this).data('subtitle'),
                            type: "warning",
                            showCancelButton: false,
                            confirmButtonColor: "#DD6B55",
                            confirmButtonText: $(this).data('answer'),
                            closeOnConfirm: false,
                            showLoaderOnConfirm: true
                        });
                    }
                    else {
                        $scope.contest.requirements[index].studentFileName = this.files[0].name;
                        $scope.contest.requirements[index].studentFile = this.files[0];
                    }
                    $scope.$apply();
                }
            });
        }, 1);
    };

    $scope.loader = function (status) {
        $("#contest-detail input").attr("disabled", status);
    };

    $scope.upload = function () {
        for (var i = 0; i < $scope.contest.requirements.length; i++) {
            if ($scope.contest.requirements[i].studentFile == null) {
                _app.functions.alert('info', 'Información', 'Adjunte el requerimiento ' + (i + 1));
                break;
            }
        }
        $scope.loader(true);

        $http({
            method: 'POST',
            url: '/web/contest/postular',
            data: _app.functions.toFormData($scope.contest),
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            $('#add').modal('hide');
            $scope.load();
            _app.functions.alert('success', 'Completado', 'Se ha postulado correctamente.');
        }).catch(function (result) {
            _app.functions.alert('error', 'Error', 'Ocurrió un error.');
        }).finally(function () {
            $scope.loader(false);
        });
    };
});
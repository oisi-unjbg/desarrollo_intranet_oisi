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
            url: `/web/certificate/list`
        },
        columns: [
            { data: "correlative" },
            { data: "name" },
            {
                data: null,
                className: 'flex',
                render: function (data, type, row, meta) {
                    return `<button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only edit">  <i class="fa fa-edit"></i></button> 
                            <button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only delete"><i class="fa fa-trash"></i></button>
                            <button data-id="${data.id}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only generate"><i class="fa fa-certificate"></i></button>`
                }
            }
        ]
    };

    $scope.get = function (id) {

        $http.get(`/web/certificate/get/${id}`).then(function (result) {
            $scope.form.id = result.data.id;
            $scope.form.name = result.data.name;
            $scope.form.hours = result.data.hours;
            $scope.form.course = result.data.course;
            $scope.form.studentId = result.data.studentId;

            var option = new Option(result.data.student, result.data.studentId, true, true);
            $("#studentId").append(option).trigger('change');
            $('#add').modal("show");

        }).catch(function () {
            _app.functions.alert('error', 'Error', 'Ocurrió un error.');
        });
    };

    $scope.delete = function (id) {
        swal({
            title: '¿Está seguro que desea eliminar el certificado?',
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
                    url: `/web/certificate/eliminar/${id}`,
                    data: _app.functions.toFormData($scope.form),
                    headers: { 'Content-Type': undefined }
                }).then(function (result) {
                    $scope.load();
                    _app.functions.alert('success', 'Completado', 'El certificado fue eliminado.');
                }).catch(function (result) {
                    _app.functions.alert('error', 'Error', 'Ocurrió un error.');
                }).finally(function () {
                });
            }
        });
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

        $($scope.id).on('click', '.generate', function () {
            var id = $(this).data("id");
            location.href = `${location.origin}/web/certificate/generar/${id}`;
        });
    };

    $scope.select = function () {
        $("#studentId").select2({
            placeholder: "Buscar...",
            dropdownParent: $("#add"),
            ajax: {
                url: "/alumnos/get",
                dataType: "json",
                data: function (params) {
                    return {
                        term: params.term
                    };
                },
                processResults: function (data, params) {
                    return {
                        results: data
                    };
                },
                cache: true
            },
            minimumInputLength: 3
        });

        $("#studentId").on('change', function () {
            $scope.form.studentId = $(this).val();            
            $scope.validate();
            setTimeout(function () {
                $scope.$apply();
            }, 1);
        });
    };

    $('#add').on('hidden.bs.modal', function () {        
        $scope.form.name = '';
        $scope.form.hours = '';
        $scope.form.course = '';
        $scope.form.studentId = '';
        $scope.form.id = '';
        $scope.invalid = true;
        $("#studentId").empty();
        $scope.$apply();
    });

    $scope.validate = function () {
        $scope.invalid = false;
        if ($scope.form.name === undefined || $scope.form.name.length === 0)
            $scope.invalid = true;
        if ($scope.form.hours === undefined || $scope.form.hours.length === 0)
            $scope.invalid = true;
        if ($scope.form.course === undefined || $scope.form.course.length === 0)
            $scope.invalid = true;
        if ($scope.form.studentId === undefined || $scope.form.studentId.length === 0)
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
            url: '/web/certificate/agregar',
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
        $scope.select();
        $scope.form = {
            id: '',
            name: '',
            hours: '',
            course: '',
            studentId: ''
        };

        $scope.invalid = true;
    };

    $scope.init();
});
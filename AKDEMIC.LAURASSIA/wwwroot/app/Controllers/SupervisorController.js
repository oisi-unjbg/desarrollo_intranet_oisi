app.controller('career', function ($scope, $http) {

    $http({
        method: 'GET',
        url: '/web/supervisor/escuelas/listar'
    }).then(function (result) {
        $scope.listsections = result.data;
    }).catch(function (result) {
        $scope.listsections = [];
    }).finally(function () {
        $("#careers-select").select2();
    });

    $("#users-select").select2({
        placeholder: "Buscar...",
        dropdownParent: $("#sections-list"),
        ajax: {
            url: "/administrativos",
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

    $("#careers-form").submit(function (e) {
        e.preventDefault();
        var fd = new FormData($("#careers-form")[0]);

        $http({
            method: 'POST',
            url: `/web/supervisor/escuelas/guardar`,
            data: fd,
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            $("#sections-list").modal('hide');
            $('#datatable').DataTable().ajax.reload();
            swal({
                title: result.data.title,
                text: result.data.message,
                type: "success",
                showCancelButton: false,
                confirmButtonColor: "#66BB6A",
                confirmButtonText: "Ok",
                cancelButtonText: result.data.cancel,
                closeOnConfirm: true
            });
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
    });

    $scope.delete = function (id) {
        $http({
            method: 'POST',
            url: `/web/supervisor/escuelas/eliminar?id=${id}`
        }).then(function (result) {
            swal({
                title: result.data.title,
                text: result.data.body,
                type: "success",
                showCancelButton: false,
                confirmButtonColor: "#66BB6A",
                confirmButtonText: "Ok",
                cancelButtonText: result.data.cancel,
                closeOnConfirm: true
            });
            $('#datatable').DataTable().ajax.reload();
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
    };
});

app.controller('department', function ($scope, $http) {

    $http({
        method: 'GET',
        url: '/web/supervisor/departamentos/listar'
    }).then(function (result) {
        $scope.listsections = result.data;
    }).catch(function (result) {
        $scope.listsections = [];
    }).finally(function () {
        $("#departments-select").select2();
    });

    $("#users-select").select2({
        placeholder: "Buscar...",
        dropdownParent: $("#sections-list"),
        ajax: {
            url: "/administrativos",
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

    $("#departments-form").submit(function (e) {
        e.preventDefault();
        var fd = new FormData($("#departments-form")[0]);

        $http({
            method: 'POST',
            url: `/web/supervisor/departamentos/guardar`,
            data: fd,
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            $("#sections-list").modal('hide');
            $('#datatable').DataTable().ajax.reload();

            swal({
                title: result.data.title,
                text: result.data.message,
                type: "success",
                showCancelButton: false,
                confirmButtonColor: "#66BB6A",
                confirmButtonText: "Ok",
                cancelButtonText: result.data.cancel,
                closeOnConfirm: true
            });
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
    });

    $scope.delete = function (id) {
        $http({
            method: 'POST',
            url: `/web/supervisor/departamentos/eliminar?id=${id}`
        }).then(function (result) {
            swal({
                title: result.data.title,
                text: result.data.body,
                type: "success",
                showCancelButton: false,
                confirmButtonColor: "#66BB6A",
                confirmButtonText: "Ok",
                cancelButtonText: result.data.cancel,
                closeOnConfirm: true
            });
            $('#datatable').DataTable().ajax.reload();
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
    };
});
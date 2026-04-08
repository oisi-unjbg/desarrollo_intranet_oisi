app.controller("ConferenceController", function (readParameters, $scope, $http, $sce) {
    $scope.SectionId = readParameters.get("s");
    $scope.isValid = false;
    $scope.integration = "1";

    _app.functions.googleKeys();

    $scope.list = [];

    $scope.view = 0;

    $http.get("/web/unit/listbysection", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listContents = result.data;
    }).catch(function (result) {
        $scope.listContents = [];
    });

    function sleep(ms) {
        return new Promise(resolve => setTimeout(resolve, ms));
    }

    async function activate(time, index) {
        await sleep(time);
        $(`.vc-${index}`).removeClass("disabled");
    }

    $http.get("/web/conference/list", {
        params: { "s": $scope.SectionId }
    }).then(function (result) {
        $scope.listRooms = result.data;

        for (var i = 0; i < result.data.length; i++) {
            if (result.data[i].timer != 0) {
                activate(result.data[i].timer * 1000, i);
            }
        }
    }).catch(function (result) {
        $scope.listRooms = [];
    }).finally(function () {
        setTimeout(function () {
            $("#table-list").DataTable({
                ordering: false,
                paging: false,
                serverSide: false,
                bFilter: false,
                bInfo: false,
                responsive: true
            });
            $(".dataTables_empty").empty();
        }, 100);
    });

    $scope.finish = function (id) {
        //$http.post(`/web/conference/finalizar/${id}`);
    };

    $scope.login = function () {

        $("#authenticate").attr("disabled", "disabled");

        $http.get("/web/conference/autenticar").then(function (result) {
            if (result != '') {
                window.open(result.data, '_blank');
            }
            $("#authenticate").attr("disabled", null);
        }).catch(function (result) {
            $("#authenticate").attr("disabled", null);
        });
    };

    $scope.getUsage = function (id, integration) {

        $scope.integration = integration;

        $http.get("/web/conference/usage", {
            params: { "id": id }
        }).then(function (result) {
            $scope.virtualClass = result.data.virtualclass;
            $scope.view = 1;
            if (result.data.usage !== "error")
                $scope.listClassroom = result.data.usage;
            else
                $scope.listClassroom = [];
        }).catch(function (result) {
            swal({
                title: "¡Lo sentimos!",
                text: result.data,
                type: "warning",
                showCancelButton: false,
                confirmButtonColor: "#DD6B55",
                confirmButtonText: "Continuar",
                closeOnConfirm: true,
                showLoaderOnConfirm: true
            });
        });
    };

    $scope.loadRecordings = function (id, integration) {

        $scope.recordings = null;
        $scope.integration = integration;

        $("#recordings").modal("show");

        $http.get("/web/conference/list/recorded", {
            params: { "id": id }
        }).then(function (result) {
            $scope.recordings = result.data;
        }).catch(function (result) {
            $scope.recordings = [];
            swal({
                title: "¡Lo sentimos!",
                text: "No se encontraron registros",
                type: "warning",
                showCancelButton: false,
                confirmButtonColor: "#DD6B55",
                confirmButtonText: "Continuar",
                closeOnConfirm: true,
                showLoaderOnConfirm: true
            });
        });
    };

    $scope.trustSrc = function (src) {
        return $sce.trustAsResourceUrl(src);
    };

    $scope.showInfo = function () {
        $("#info").modal("show");
    };

    $scope.copyUrl = function (url, id, sid) {

        if (url == '') {
            url = `${location.origin}/web/conference/launchclass?s=${sid}&id=${id}&shared=true`;
        }

        var el = document.createElement('textarea');
        el.value = url;
        document.body.appendChild(el);
        el.select();
        document.execCommand('copy');
        document.body.removeChild(el);

        swal({
            title: "Enlace copiado",
            text: url,
            type: "info",
            showCancelButton: false,
            confirmButtonColor: "#0072B1",
            confirmButtonText: "Aceptar",
            closeOnConfirm: true,
            showLoaderOnConfirm: false
        });
    }

    $scope.edit = function (item) {
        $scope.id = item.id;
        $scope.url = item.url;
        $("#edit").modal("show");
    };

    $scope.saveVC = function () {
        var data = {
            id: $scope.id,
            url: $scope.url
        };

        $http({
            method: 'POST',
            url: '/web/conference/editar',
            data: _app.functions.toFormData(data),
            headers: { 'Content-Type': undefined }
        }).then(function (result) {
            swal({
                title: 'Correcto',
                text: 'Se editó la videoconferencia',
                type: "success",
                showCancelButton: false,
                confirmButtonColor: "#66BB6A",
                confirmButtonText: "Ok",
                closeOnConfirm: false
            }, function () {
                window.location.reload();
            });
        }).catch(function (result) {
            swal({
                title: 'Error',
                text: 'Ocurrió un error en el servidor',
                type: "error",
                showCancelButton: false,
                confirmButtonColor: "#EF5350",
                confirmButtonText: "Ok",
                closeOnConfirm: false
            }, function () {
                $("#edit").modal("hide");
            });
        });
    };

    $scope.addVC = function () {
        $scope.list.push({
            name: '',
            contentId: '',
            start: '',
            minutes: 60
        });

        setTimeout(function () {

            loadDatePicker($("#culture").val());

            $('.datepicker-init').click(function () {
                var input = $('.datepicker');
                input.trigger('input');
                input.trigger('change');
                $scope.validateVC();
            });

            $('.datepicker-init').on("dp.change", function (e) {
                if ($(e.target).val() === '') {
                    $(this).val(e.oldDate._i);
                    $(this).datetimepicker('hide');
                }
                else {
                    var index = parseInt(this.id.split("-")[1]);
                    $scope.list[index].start = $(e.target).val();
                    $scope.$apply();
                    $scope.validateVC();
                }
                $scope.$apply();
            });
        }, 1);
    };

    $scope.delete = function (index) {
        $scope.list.splice(index, 1);
    };

    $scope.setIntegration = function (value) {
        $scope.integration = value;
    };

    $scope.validateVC = function () {

        $scope.isValid = true;

        if ($scope.integration == '1' || $scope.integration == '2') {
            if ($scope.config.isValid == false) {
                $scope.isValid = false;
            }
        }

        for (var i = 0; i < $scope.list.length; i++) {

            $scope.list[i].start = $("#start-" + i).val();

            if ($scope.list[i].name == null || $scope.list[i].name == '') {
                $scope.isValid = false;
            }
            if ($scope.list[i].start == null || $scope.list[i].start == '') {
                $scope.isValid = false;
            }
            if ($scope.list[i].minutes == null || $scope.list[i].minutes == '') {
                $scope.isValid = false;
            }
            if (isNaN($scope.list[i].minutes)) {
                $scope.isValid = false;
            }
            if ($scope.list[i].minutes < 1) {
                $scope.isValid = false;
            }

            if ($scope.integration == '0') {
                if ($scope.list[i].url == '' || $scope.list[i].url == null) {
                    $scope.isValid = false;
                }
            }
        }
    };

    $scope.saveList = function () {

        $("#formList input").attr("disabled", true);
        $("#formList select").attr("disabled", true);
        $("#saveList").attr("disabled", true);

        if ($scope.integration == '3') {
            $scope.addEvents();
        }

        else {
            var data = {
                sectionId: $scope.SectionId,
                list: $scope.list,
                integration: $scope.integration
            };

            $http({
                method: 'POST',
                url: `/web/conference/bulk-create`,
                data: _app.functions.toFormData(data),
                headers: { 'Content-Type': undefined }
            }).then(function (result) {
                swal({
                    title: result.data.title,
                    text: result.data.text,
                    type: "success",
                    showCancelButton: false,
                    confirmButtonColor: "#66BB6A",
                    confirmButtonText: "Ok",
                    closeOnConfirm: false
                }, function () {
                    location.reload();
                });
            }).catch(function (result) {
                swal({
                    title: result.data.title,
                    text: result.data.text,
                    type: "error",
                    showCancelButton: false,
                    confirmButtonColor: "#EF5350",
                    confirmButtonText: "Ok",
                    closeOnConfirm: false
                }, function () {
                    location.reload();
                });
            }).finally(function () {
                $scope.view = 0;
                $("#formList input").attr("disabled", false);
                $("#formList select").attr("disabled", false);
                $("#saveList").attr("disabled", false);
            });
        }
    };

    $scope.addEvents = function () {

        $scope.index = 0;
        $scope.length = $scope.list.length;

        for (var i = 0; i < $scope.list.length; i++) {

            var start = $("#start-" + i).data("DateTimePicker").date()._d;
            var end = new Date(start.getTime() + $scope.list[i].minutes * 60000);

            var parameters = {
                'summary': $scope.list[i].name,
                'description': $scope.list[i].name,
                'start': {
                    'dateTime': start,
                    'timeZone': 'America/Lima'
                },
                'end': {
                    'dateTime': end,
                    'timeZone': 'America/Lima'
                },
                'conferenceData': {
                    'createRequest': {
                        'requestId': 'someRandomKey'
                    }
                },
                'recurrence': [],
                'attendees': [],
                'reminders': {
                    'useDefault': false,
                    'overrides': [
                        { 'method': 'email', 'minutes': 24 * 60 },
                        { 'method': 'popup', 'minutes': 10 }
                    ]
                }
            };

            var request = gapi.client.calendar.events.insert({
                'calendarId': 'primary',
                'resource': parameters,
                'conferenceDataVersion': 1,
                'sendNotifications': true
            });

            request.execute(function (event) {
                $scope.list[$scope.index].googleId = event.id;
                $scope.list[$scope.index].hangout = event.hangoutLink;
                $scope.list[$scope.index].activity = 'class';
                $scope.list[$scope.index].sectionId = $scope.SectionId;
                $scope.list[$scope.index].description = $scope.list[$scope.index].name;
                $scope.list[$scope.index].integration = $scope.integration;

                var data = $scope.list[$scope.index];
                $scope.index++;

                $http({
                    method: 'POST',
                    url: `/web/unit/recursos/guardar`,
                    data: _app.functions.toFormData(data),
                    headers: { 'Content-Type': undefined }
                }).then(function (result) {
                    if ($scope.index + 1 >= $scope.length) {
                        swal({
                            title: result.data.title,
                            text: result.data.text,
                            type: "success",
                            showCancelButton: false,
                            confirmButtonColor: "#66BB6A",
                            confirmButtonText: "Ok",
                            closeOnConfirm: false
                        }, function () {
                            location.reload();
                        });
                    }
                }).catch(function (result) {
                    if ($scope.index + 1 >= $scope.length) {
                        swal({
                            title: result.data.title,
                            text: result.data.text,
                            type: "error",
                            showCancelButton: false,
                            confirmButtonColor: "#EF5350",
                            confirmButtonText: "Ok",
                            closeOnConfirm: false
                        }, function () {
                            location.reload();
                        });
                    }
                }).finally(function () {
                    if ($scope.index + 1 >= $scope.length) {
                        $scope.view = 0;
                        $("#formList input").attr("disabled", false);
                        $("#formList select").attr("disabled", false);
                        $("#saveList").attr("disabled", false);
                    }
                });
            });
        }
    };

    $scope.cleanUrls = function () {
        for (var i = 0; i < $scope.list.length; i++) {
            $scope.list[i].url = '';
        }
    };

    //credentials
    {
        $scope.showModal = false;

        $scope.handleAuthClick = function () {
            $scope.isSignedIn = gapi.auth2.getAuthInstance().isSignedIn.get();
            $scope.checkSigninStatus($scope.isSignedIn);
        };

        $scope.checkSigninStatus = function (isSignedIn) {
            if (isSignedIn) {
                $scope.config.isValid = true;
                $scope.config.googleEmail = gapi.auth2.getAuthInstance().currentUser.get().getBasicProfile().getEmail();
            } else {
                $scope.config.isValid = false;

                Promise.resolve(gapi.auth2.getAuthInstance().signIn()).then(() => {

                    $scope.config.isValid = true;
                    $scope.config.googleEmail = gapi.auth2.getAuthInstance().currentUser.get().getBasicProfile().getEmail();

                    setInterval(function () { $scope.$apply(); }, 1);
                });
            }
        };

        $scope.signOut = function () {
            signOut();
            $scope.config.isValid = false;
            $scope.config.googleEmail = null;
        };

        $scope.validateEmail = function (email) {
            const re = /^(([^<>()\[\]\\.,;:\s@"]+(\.[^<>()\[\]\\.,;:\s@"]+)*)|(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
            return re.test(String(email).toLowerCase());
        };

        $scope.loadConfig = function () {

            if ($scope.integration == '4') {
                return;
            }
            if ($scope.integration == '3') {
                if (gapi.auth2.getAuthInstance().isSignedIn.get()) {
                    $scope.config.googleEmail = gapi.auth2.getAuthInstance().currentUser.get().getBasicProfile().getEmail();
                }
                return;
            }

            $http({
                method: 'GET',
                url: `/web/unit/credenciales-api/${$scope.integration}`
            }).success(function (result) {
                if ($scope.integration == '4' || $scope.integration == '3') return;
                $scope.config = result;
            }).error(function () {
                if ($scope.integration == '4' || $scope.integration == '3') return;
                $scope.config = {
                    id: '',
                    email: '',
                    password: '',
                    isValid: false
                };
            });
        };

        $scope.showModalConfig = function () {
            $("#config-modal").modal("show");
            $scope.showModal = true;
        };

        $('#config-modal').on('hidden.bs.modal', function () {
            $scope.loadConfig();
            $scope.showModal = false;
        });

        $scope.validateConfig = function () {
            $scope.config.isValid = true;
            $scope.config.emailMessage = "";
            if ($scope.config.password == null || $scope.config.password == '') {
                $scope.config.isValid = false;
            }
            if ($scope.config.email == null || $scope.config.email == '') {
                $scope.config.isValid = false;
            }
            else if ($scope.validateEmail($scope.config.email) == false) {
                $scope.config.isValid = false;
                $scope.config.emailMessage = 'Formato de correo no válido.';
            }
            //else if (!$scope.config.email.includes(`@${$("#institution").val()}.edu.pe`) && !$scope.config.email.includes("@enchufate.pe")) {
            //    $scope.config.isValid = false;
            //    $scope.config.emailMessage = 'El correo no pertenece a la institución.';
            //}
            //if ($("#integration").val() == '3') {
            //    $scope.config.isValid = true;
            //}
        };

        $scope.saveConfig = function () {
            if ($scope.integration == '3' || $scope.integration == '4') {
                return;
            }

            $scope.config.integration = $scope.integration;

            $http({
                method: 'POST',
                url: `/web/unit/credenciales-api/${$scope.integration}`,
                data: _app.functions.toFormData($scope.config),
                headers: { 'Content-Type': undefined }
            }).success(function (result) {
                _app.functions.alert('success', result.title, result.text);
                $("#config-modal").modal("hide");
            }).error(function (result) {
                _app.functions.alert('error', result.title, result.text);
            });
        };

        $scope.config = {};

        //$scope.loadConfig();
    }
});
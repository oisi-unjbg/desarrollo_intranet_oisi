
function dateTimeFormat() {
    var format;

    switch ($("#culture").val()) {
        case "es":
            format = "DD/MM/YYYY HH:mm";
            break;
        case "pt":
            format = "DD/MM/YYYY HH:mm";
            break;
        case "en":
            format = "MM/DD/YYYY HH:mm";
            break;
        default:
            format = "DD/MM/YYYY HH:mm";
    }
    return format;
}

var _app = {
    constants: {
        datepicker: {
            widgetPositioning: {
                horizontal: 'left'
            },
            icons: {
                time: "fa fa-clock-o",
                date: "fa fa-calendar",
                up: "fa fa-arrow-up",
                down: "fa fa-arrow-down"
            },
            format: 'DD/MM/YYYY'
        },
        datetimepicker: {
            widgetPositioning: {
                horizontal: 'left'
            },
            icons: {
                time: "fa fa-clock-o",
                date: "fa fa-calendar",
                up: "fa fa-arrow-up",
                down: "fa fa-arrow-down"
            },
            format: "DD/MM/YYYY HH:mm"
        },
        datetimepickerEn: {
            widgetPositioning: {
                horizontal: 'left'
            },
            icons: {
                time: "fa fa-clock-o",
                date: "fa fa-calendar",
                up: "fa fa-arrow-up",
                down: "fa fa-arrow-down"
            },
            format: "MM/DD/YYYY HH:mm"
        }
    },
    functions: {
        alert: function (type, title, text, url, cancel) {
            swal({
                title: title,
                text: text,
                type: type,
                showCancelButton: cancel == null ? false : true,
                confirmButtonColor: type === 'error' ? '#EF5350' : type == 'info' ? '#0072B1' : '#66BB6A',
                confirmButtonText: "Ok",
                cancelButtonText: cancel,
                closeOnConfirm: true
            }, function (isconfirm) {
                if (isconfirm && url != undefined) {
                    document.location.href = url;
                }
            });
        },
        error: function (result) {
            if (result.status === 401) {
                _app.functions.alert('Error', 'Sesión caducada, vuelva a iniciar sesión.');
            }
            else if (result.status === 403) {
                _app.functions.alert('Error', 'Usuario no autorizado.');
            }
            else if (result.status === 404) {
                _app.functions.alert('Error', 'Tamaño de datos muy grande, adjunte como máximo 50MB en total.');
            }
            else if (result.status === 408) {
                _app.functions.alert('Error', 'Tiempo de respuesta del servidor excedida.');
            }
            else if (result.status === 502) {
                _app.functions.alert('Error', 'Se perdió la conexión al servidor.');
            }
            else {
                _app.functions.alert('Error', result.data);
            }
        },
        googleKeys: function () {
            if ($("#theme").val() == 'unamad') {
                CLIENT_ID = '632681951948-agvm4htnegvglps5i0h13tfl0sd526e7.apps.googleusercontent.com';
                API_KEY = 'AIzaSyArfifuvMJE6rfiU6Xpg80VwpUTB6v4uNU';
                CLIENT_SECRET = 'thuolvmMQXLUJdm3tQYYdQYx';
            }
            else if ($("#theme").val() == 'unah') {
                CLIENT_ID = '369644645826-971ksbs8hqtn5kbtbbcib1dc6joipb8j.apps.googleusercontent.com';
                API_KEY = 'AIzaSyAIsE1BSfc4ICbMT10czuOapt26c2WMNJ4';
                CLIENT_SECRET = '7JJZwDzq692h_8vTrScDAWfD';
            }
            else if ($("#theme").val() == 'unf') {
                CLIENT_ID = '1085488145520-uea9o3623ag2vrja00q7q6143n6rhkbh.apps.googleusercontent.com';
                API_KEY = 'AIzaSyCuMUKrZJssKe84I5Wr58DCFpckKZ-XSmE';
                CLIENT_SECRET = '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';
            }
            else if ($("#theme").val() == 'unsch') {
                CLIENT_ID = '959790896159-np13othrnbeot9r0tciphck3r84ogqq9.apps.googleusercontent.com';
                API_KEY = 'AIzaSyA8JwAw3voQ_XkzSri80IuQGKvtwbAc1D8';
                CLIENT_SECRET = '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';
            }
            else if ($("#theme").val() == 'untumbes') {
                CLIENT_ID = '597098791046-8224tqsom3bvofvtcnnfj1ggtif4vi1l.apps.googleusercontent.com';
                API_KEY = 'AIzaSyDRA2y6-furotB7kr4VEErSkyISVmnhT0I';
                CLIENT_SECRET = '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';

                //cjacinto
                CLIENT_ID = '940273603373-ebs121tqgp2jqi9jnqprhbtpr8nttche.apps.googleusercontent.com';
                API_KEY = 'AIzaSyDMHNu9kye-860zVHXGIyO12rE5KueoFTA';
                CLIENT_SECRET = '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';
            }
            else {
                CLIENT_ID = '325966847347-e3004hm3v1hfgel2mrq6psi4qpudlk39.apps.googleusercontent.com';
                API_KEY = 'AIzaSyA6FaRNRqpxEjhfW4DsvVh2gWs8xGRFy4Y';
                CLIENT_SECRET = 'thuolvmMQXLUJdm3tQYYdQYx';
            }
        },
        toFormData: function (obj, form, namespace) {
            let fd = form || new FormData();
            let formKey;
            for (let property in obj) {
                if (property === 'image' || property === '$$hashKey') {
                    continue;
                }
                if (obj.hasOwnProperty(property) && obj[property]) {
                    if (namespace) {
                        formKey = namespace + '[' + property + ']';
                    } else {
                        formKey = property;
                    }
                    if (obj[property] instanceof Date) {
                        fd.append(formKey, obj[property].toISOString());
                    }
                    else if (typeof obj[property] === 'object' && !(obj[property] instanceof File)) {
                        _app.functions.toFormData(obj[property], fd, formKey);
                    } else {
                        fd.append(formKey, obj[property]);
                    }
                }
            }
            return fd;
        },
    }
};
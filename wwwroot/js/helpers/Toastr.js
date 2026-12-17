import toastr from 'toastr'

toastr.options.escapeHtml = false;

function Toastr(type, message) {
    if (type === 'success') {
        return toastr.success(message, 'Success');
    }
    else if (type === 'error') {
        return toastr.error(message, 'Error');
    }
    else if (type === 'warning') {
        return toastr.warning(message, 'Warning');
    }
    else if (type === 'info') {
        return toastr.info(message, 'Info');
    }

}

export default Toastr;
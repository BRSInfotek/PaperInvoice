// This script is responsible for configuring webpack for building and bundling assets.
// It sets up rules for handling JavaScript and CSS files, optimization for minimizing files,
// and plugins for extracting CSS into separate files.

// NOTE: Please replace 'BRS07' with the prefix of your module.

const path = require('path');
const MiniCssExtractPlugin = require('mini-css-extract-plugin');
const CssMinimizerPlugin = require('css-minimizer-webpack-plugin');
const TerserPlugin = require('terser-webpack-plugin');
const { CleanWebpackPlugin } = require('clean-webpack-plugin');
const fs = require('fs');

// Function to delete files by pattern from a directory
const deleteFilesByPattern = (directory, pattern) => {
    const files = fs.readdirSync(directory);
    const regex = new RegExp(pattern);
    files.forEach(file => {
        if (regex.test(file)) {
            fs.unlinkSync(path.join(directory, file));
        }
    });
};


// Delete JavaScript and CSS files with specific patterns
//deleteFilesByPattern(path.resolve(__dirname, 'Areas/BRS07/Contents'), /^BRS07\.all\.min\d+\.\d+\.\d+\.\d+\.css$/);
deleteFilesByPattern(path.resolve(__dirname, 'Areas/BRS07/Contents'), /^BRS07\.all\.min\.css$/);

// Define versions for different asset types
const versions = {
    'BRS07.all': '1.0.1.0' // JS Version
    //'React': '1.0.0.0', // React version
    //'BRS07': '1.0.1.0' // CSS version
};

module.exports = {
    mode: 'production', // or 'production' 'development'
    entry: {
        //'BRS07Js': './Areas/BRS07/Scripts/src/BRS07js.js',
       // 'BRS07reactjs': './Areas/BRS07/Scripts/src/BRS07reactjs.js',
        //'BRS07Style': './Areas/BRS07/Contents/src/BRS07Style.css'
        'BRS07.all': './Areas/BRS07/Scripts/src/BRS07js.js'
        //'React': './Areas/BRS07/Scripts/src/BRS07reactjs.js',
        //'BRS07': './Areas/BRS07/Contents/src/BRS07css.css'
    },
    output: {
        // Output file names with versioning
        filename: ({ chunk }) => {
            const name = chunk.name;
            const version = versions[name] || '1.0.0'; // Default version if not specified
            return `${name}.min.js`;
        },
        path: path.resolve(__dirname, 'Areas/BRS07/Scripts/dist')
    },
    resolve: {
        extensions: ['.jsx', '.js'],
    },
    module: {
        rules: [
            {
                // Rule for handling JavaScript/JSX files
                test: /\.(js|jsx)$/,
                exclude: /node_modules/,
                use: {
                    loader: 'babel-loader'
                },
            },
            {
                // Rule for handling CSS/Sass files
                test: /\.(css|sass)$/,
                use: [MiniCssExtractPlugin.loader, {
                    loader: 'css-loader',
                    options: {
                        url: false,
                    }
                }
				// ,
                // {
                    // loader: 'sass-loader',
                    // options: {
                        // sassOptions: {
                            // url: false
                        // }
                    // }
                // }
                ],
            }
        ]
    },
    plugins: [
        // Plugin for extracting CSS into separate files
        new CleanWebpackPlugin(),
        new MiniCssExtractPlugin({
            filename: ({ chunk }) => {
                const name = chunk.name;
                const version = versions[name] || '1.0.0'; // Default version if not specified
                return `../../Contents/${name}.all.min.css`;
            },
        }),
	],
    optimization: {
		minimize: true, // Webpack 5 uses "minimize" instead of "minimizer"
		minimizer: [
			new CssMinimizerPlugin(), // Minify CSS
			new TerserPlugin({
				terserOptions: {
					format: {
						comments: false,
					},
				},
				extractComments: false,
			}), // Minify JavaScript
		]
	},
};

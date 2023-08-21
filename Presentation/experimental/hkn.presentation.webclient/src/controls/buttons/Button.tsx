import React from "react";
import { cva, VariantProps } from "class-variance-authority";

const buttonStyles = cva(
  '', 
  {
      variants: {
        intent: {
          primary: [
            "text-white font-medium",
            "bg-primary-700 hover:bg-primary-800 focus:ring-4 focus:ring-primary-300",
            "px-5 py-2.5 mr-2 mb-2"
          ],
          critical: [
            "text-white font-medium",
            "bg-red-700 hover:bg-red-800 focus:ring-4 focus:ring-red-300 focus:outline-none",
            "px-5 py-2.5 mr-2 mb-2"
          ]
        },
        shape: {
          square: "rounded-none",
          rounded: "rounded-lg",
          pill: "rounded-full"
        },
        size: {
          small: [
            "text-xs",
            "px-3 py-2 mr-2 mb-2"
          ],
          standard: [
            "text-sm",
            "px-5 py-2.5 mr-2 mb-2"
          ],
          large: [
            "text-base",
            "px-5 py-3 mr-2 mb-2"
          ],
          massive: [
            "text-base",
            "px-6 py-3.5 mr-2 mb-2"
          ],
        },
        fullwidth: {
          true: "w-full"
        }
      },
      defaultVariants: {
        intent: 'primary',
        shape: 'rounded',
        size: 'standard',
        fullwidth: false
      }
  }
);

export interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement>, VariantProps<typeof buttonStyles> { 
  children?: React.ReactNode | React.ReactNode[];
}

export const Button = React.forwardRef<HTMLButtonElement, ButtonProps>(({
  children,
  intent,
  shape,
  size,
  fullwidth,
  className,
  ...props
} : ButtonProps, ref) => {
  return (
      <>
          <button ref={ref} className={buttonStyles({intent, shape, size, fullwidth, className})} {...props}>
            {children}
          </button>
      </>
  );
});

export default Button;